using ComputahUsahs.Models;
using ComputahUsahs.Models.Enums;
using ComputahUsahs.Data;
using Microsoft.EntityFrameworkCore;

namespace ComputahUsahs.Services;

public class ContributorRepository : IContributorRepository
{
    private readonly ApplicationDbContext _db;

    public ContributorRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Contributor> CreateAsync(Contributor contributor)
    {
        await _db.Contributors.AddAsync(contributor);
        await _db.SaveChangesAsync();

        return contributor;
    }

    public async Task<bool> DeleteAsync(string userId, int projectId)
    {
        var contributor = await ReadAsync(userId, projectId);

        if (contributor is null)
        {
            return false;
        }

        _db.Contributors.Remove(contributor);
        await _db.SaveChangesAsync();

        return true;
    }

    public async Task<ICollection<Contributor>> ReadAllAsync(int projectId)
    {
        return await _db.Contributors.Where(c => c.ProjectId == projectId).Include(c => c.User).ToListAsync();
        
    }

    public async Task<Contributor?> ReadAsync(string userId, int projectId)
    {
        return await _db.Contributors.Include(c => c.User).FirstOrDefaultAsync(c => c.UserId == userId && c.ProjectId == projectId);
    }

    public async Task<bool> StatusAsync(string userId, int projectId)
    {
        return await _db.Contributors.AnyAsync(c => c.UserId == userId && c.ProjectId == projectId);
    }

    public async Task<bool> UpdateRoleAsync(string userId, int projectId, ContributorRole contributorRole)
    {
        var status = await ReadAsync(userId, projectId);

        if (status is null)
        {
            return false;
        }

        status.ContributorRole = contributorRole;

        await _db.SaveChangesAsync();

        return true;
    }
}