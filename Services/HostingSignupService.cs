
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

    // Retrieves hosting registrations within the rolling 12 month schedule.
    public async Task<List<HostingSignup>> GetHostingSignupsAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();

        // Get today's date and the first day of the current month so we can filter for future hosting signups.
        var today = DateOnly.FromDateTime(DateTime.Today);
        var currentMonth = new DateOnly(today.Year, today.Month, 1);
        var endMonth = currentMonth.AddMonths(12);

        return await db.HostingSignups
            .AsNoTracking()
            .Include(h => h.Book)
            .Include(h => h.HostUser)
            .Where(h => h.HostingDate >= currentMonth && h.HostingDate < endMonth)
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

        // Calculate the valid hosting date range.
        var today = DateOnly.FromDateTime(DateTime.Today);
        var currentMonth = new DateOnly(today.Year, today.Month, 1);
        var endMonth = currentMonth.AddMonths(12);

        // Verify that the hosting date is not in the past.
        if (signup.HostingDate < today)
        {
            throw new InvalidOperationException(
                "The hosting date cannot be in the past.");
        }

        // Verify that the hosting date is within the schedule.
        if (signup.HostingDate >= endMonth)
        {
            throw new InvalidOperationException(
                "The hosting date must be within the 12-month schedule.");
        }

        // Check whether someone has already signed up for this month.
        var monthStart = new DateOnly(
            signup.HostingDate.Year,
            signup.HostingDate.Month,
            1);

        var monthEnd = monthStart.AddMonths(1);

        //.AnyAsync returns a Boolean indicating whether any matching records exist
        var monthIsReserved = await db.HostingSignups
            .AnyAsync(h => h.HostingDate >= monthStart && 
                        h.HostingDate < monthEnd);

        if (monthIsReserved)
        {
            throw new InvalidOperationException(
                "Someone has already signed up to host this month.");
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

    //Gets the hosting signup by id including month, book, and host.
    public async Task<HostingSignup?> GetHostingSignupByIdAsync(int id)
    {
        await using var db = await _factory.CreateDbContextAsync();

        return await db.HostingSignups
            .AsNoTracking()
            .Include(h => h.Book)   
            .Include(h => h.HostUser)         
            .FirstOrDefaultAsync(h => h.Id == id);
    }

    // Updates an existing hosting signup after validating book availability and date.
    public async Task UpdateHostingSignupAsync(
    int id,
    string currentUserId,
    int bookId,
    DateOnly hostingDate)
    {
        await using var db = await _factory.CreateDbContextAsync();


        // HOST
        // Retrieve the hosting sign up including the book.
        var hostingSignup = await db.HostingSignups
            .Include(h => h.Book)
            .FirstOrDefaultAsync(h => h.Id == id);

        //Verify that the host matches the current user.
        if (hostingSignup == null || string.IsNullOrEmpty(currentUserId) || hostingSignup.HostUserId != currentUserId)
        {
            throw new InvalidOperationException(
                "You are not authorized to update this hosting signup.");
        }


        // BOOK
        // Verify that the book matches the current book or is available.
        var book = await db.Books
            .FirstOrDefaultAsync(b => b.Id == bookId);

        if (book == null || (book.IsSelected && book.Id != hostingSignup.BookId))
        {
            throw new InvalidOperationException(
                "The selected book is not available.");
        }

        // DATE
        // Calculate the valid hosting date range.
        var today = DateOnly.FromDateTime(DateTime.Today);
        var currentMonth = new DateOnly(today.Year, today.Month, 1);
        var endMonth = currentMonth.AddMonths(12);

        // Verify that the existing meeting has not already occurred.
        if (hostingSignup.HostingDate < today)
        {
            throw new InvalidOperationException(
                "Past meetings cannot be edited.");
        }

        // Verify that the hosting date is not in the past.
        if (hostingDate < today)
        {
            throw new InvalidOperationException(
                "The hosting date cannot be in the past.");
        }

        // Verify that the hosting date is within the schedule.
        if (hostingDate >= endMonth)
        {
            throw new InvalidOperationException(
                "The hosting date must be within the 12-month schedule.");
        }

        // Verify that the new hosting date is within the original month.
        if (hostingDate.Year != hostingSignup.HostingDate.Year ||
            hostingDate.Month != hostingSignup.HostingDate.Month)
        {
            throw new InvalidOperationException(
                "The hosting date must remain within the original month.");
        }

        // CHANGES
        // Check whether the selected book has changed.
        if (bookId != hostingSignup.BookId)
        {
            // Make the original book available again.
            hostingSignup.Book.IsSelected = false;

            // Mark the new book as selected.
            book.IsSelected = true;

            // Associate the new book with the hosting signup.
            hostingSignup.BookId = bookId;
        }

        // Update the hosting date.
        hostingSignup.HostingDate = hostingDate;

        await db.SaveChangesAsync();
    }

     // Deletes an existing hosting signup after validating ownership and date.
    public async Task DeleteHostingSignupAsync(
    int id,
    string currentUserId
)
    {
        await using var db = await _factory.CreateDbContextAsync();


        // HOST
        // Retrieve the hosting sign up including the book.
        var hostingSignup = await db.HostingSignups            
            .Include(h => h.Book)                        
            .FirstOrDefaultAsync(h => h.Id == id);

        //Verify that the host matches the current user.
        if (hostingSignup == null || string.IsNullOrEmpty(currentUserId) || hostingSignup.HostUserId != currentUserId)
        {
            throw new InvalidOperationException(
                "You are not authorized to delete this hosting signup.");
        }


        // DATE
        // Get today's date.
        var today = DateOnly.FromDateTime(DateTime.Today);

        // Verify that the existing meeting has not already occurred.
        if (hostingSignup.HostingDate < today)
        {
            throw new InvalidOperationException(
                "Past meetings cannot be deleted.");
        }        
        
        
        // CHANGES
        // Make the original book available again.
        hostingSignup.Book.IsSelected = false;        

        // Remove the hosting registration.
        db.HostingSignups.Remove(hostingSignup);

        // Save all changes to the database.
        await db.SaveChangesAsync();
    }

}
