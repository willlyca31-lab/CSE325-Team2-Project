
using CSE325_Team2_Project.Data;
using CSE325_Team2_Project.Models;
using Microsoft.EntityFrameworkCore;

namespace CSE325_Team2_Project.Services;

// Handles database operations for book club hosting signups.
public class HostingSignupService
{
    private readonly IDbContextFactory<ApplicationDbContext> _factory;

    public HostingSignupService(
        IDbContextFactory<ApplicationDbContext> factory)
    {
        _factory = factory;
    }

    // Retrieves books available for hosting.
    public async Task<List<Book>> GetAvailableBooksAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();

        return await db.Books
            .AsNoTracking()
            .Where(b => !b.IsSelected)
            .OrderBy(b => b.Title)
            .ToListAsync();
    }

    // Retrieves all future hosting registrations (excludes past dates).    
    public async Task<List<HostingSignup>> GetHostingSignupsAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();

        var today = DateOnly.FromDateTime(DateTime.Today);

        return await db.HostingSignups
            .AsNoTracking()
            .Include(h => h.Book)
            .Include(h => h.HostUser)
            .Where(h => h.HostingDate >= today)
            .OrderBy(h => h.HostingDate)
            .ToListAsync();
    }

    // Creates a hosting signup after validating book availability and date.
    public async Task CreateHostingSignupAsync(HostingSignup signup)
    {
        await using var db = await _factory.CreateDbContextAsync();

        // Retrieve the selected book.
        var book = await db.Books
            .FirstOrDefaultAsync(b => b.Id == signup.BookId);

        // Verify that the book exists.
        if (book == null)
        {
            throw new InvalidOperationException(
                "The selected book does not exist.");
        }

        // Verify that the book is available.
        if (book.IsSelected)
        {
            throw new InvalidOperationException(
                "The selected book has already been selected for a meeting.");
        }

        // Verify that the hosting date is not in the past.
        if (signup.HostingDate < DateOnly.FromDateTime(DateTime.Today))
        {
            throw new InvalidOperationException(
                "The hosting date cannot be in the past.");
        }

        // Mark the book as selected.
        book.IsSelected = true;

        // Add the hosting signup.
        db.HostingSignups.Add(signup);

        await db.SaveChangesAsync();
    }

    // Gets the next upcoming meeting (today or later), with its book and host.
    public async Task<HostingSignup?> GetNextMeetingAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        var today = DateOnly.FromDateTime(DateTime.Today);

        return await db.HostingSignups
            .Include(h => h.Book)
            .Include(h => h.HostUser)
            .Where(h => h.HostingDate >= today)
            .OrderBy(h => h.HostingDate)
            .FirstOrDefaultAsync();
    }
}
