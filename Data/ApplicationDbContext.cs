
using CSE325_Team2_Project.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;

namespace CSE325_Team2_Project.Data;

// Main database context for Novel Gatherings.
// Extends ASP.NET Core Identity to manage application users.
// public class ApplicationDbContext(
//     DbContextOptions<ApplicationDbContext> options)
//     : IdentityDbContext<ApplicationUser>(options)
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options), IDataProtectionKeyContext
{
    // Stores ASP.NET Core's encryption keys so logins survive redeploys
    public DbSet<DataProtectionKey> DataProtectionKeys { get; set; } = default!;

    // Stores all books registered in the application.
    public DbSet<Book> Books { get; set; } = default!;

    // Stores hosting registration requests.
    public DbSet<HostingSignup> HostingSignups { get; set; } = default!;

    // Configures database relationships and constraints.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Preserve all existing ASP.NET Core Identity configurations.
        base.OnModelCreating(modelBuilder);

        // Connects hosting registrations to their hosts.
        modelBuilder.Entity<HostingSignup>()
            .HasOne(h => h.HostUser)
            .WithMany()
            .HasForeignKey(h => h.HostUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Connects hosting registrations to selected books.
        modelBuilder.Entity<HostingSignup>()
            .HasOne(h => h.Book)
            .WithMany()
            .HasForeignKey(h => h.BookId)
            .OnDelete(DeleteBehavior.Restrict);

        // Connects each book to the member who recommended it.
        // If that member deletes their account, the book stays and the link is cleared.
        modelBuilder.Entity<Book>()
            .HasOne(b => b.RecommendedBy)
            .WithMany()
            .HasForeignKey(b => b.RecommendedByUserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
