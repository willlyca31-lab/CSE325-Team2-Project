using CSE325_Team2_Project.Data;
using Microsoft.EntityFrameworkCore;

namespace CSE325_Team2_Project.Services;

// Contains database functions for retrieving book club members.
public class MembershipService
{
    private readonly IDbContextFactory<ApplicationDbContext> _factory;

    public MembershipService(
        IDbContextFactory<ApplicationDbContext> factory)
    {
        _factory = factory;
    }

    // Retrieves all registered book club members.
    public async Task<List<ApplicationUser>> GetMembersAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();

        return await db.Users
            .AsNoTracking()
            .OrderBy(u => u.FullName) //Need to change to last name then first name after merge
            .ToListAsync();
    }
}