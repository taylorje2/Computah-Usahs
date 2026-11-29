using ComputahUsahs.Models;
using ComputahUsahs.Models.Enums;
using ComputahUsahs.Data;
using Microsoft.EntityFrameworkCore;

namespace ComputahUsahs.Services;

/// <summary>
/// Repo for project contributors.
/// </summary>
public class ContributorRepository : IContributorRepository
{
    private readonly ApplicationDbContext _db;

    /// <summary>
    /// Constructor for the contributor repo.
    /// </summary>
    /// <param name="db">The database context.</param>
    public ContributorRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Async for adding a contributor to a project.
    /// </summary>
    /// <param name="contributor">Contributor object</param>
    /// <returns>The contributor that was added.</returns>
    public async Task<Contributor> CreateAsync(Contributor contributor)
    {
        await _db.Contributors.AddAsync(contributor);
        await _db.SaveChangesAsync();

        return contributor;
    }

    /// <summary>
    /// Async for removing a contributor from a project.
    /// </summary>
    /// <param name="userId">the ID associated with the contributor/user</param>
    /// <param name="projectId">the ID of the project that the contributor is being removed from</param>
    /// <returns>True when the contributor was removed; otherwise false.</returns>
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

    /// <summary>
    /// Async for reading all contributors in a project.
    /// </summary>
    /// <param name="projectId">The identifier of the project.</param>
    /// <returns>A list of the contributors of a project</returns>
    public async Task<ICollection<Contributor>> ReadAllAsync(int projectId)
    {
        return await _db.Contributors.Where(c => c.ProjectId == projectId).Include(c => c.User).ToListAsync();
        
    }

    /// <summary>
    /// Async for reading a specific contributor in a project.
    /// </summary>
    /// <param name="userId">The ID of the contributor/user being viewed</param>
    /// <param name="projectId">The identifier of the project.</param>
    /// <returns>The contributor being requested</returns>
    public async Task<Contributor?> ReadAsync(string userId, int projectId)
    {
        return await _db.Contributors.Include(c => c.User).FirstOrDefaultAsync(c => c.UserId == userId && c.ProjectId == projectId);
    }

    /// <summary>
    /// Async for checking if a user is in a project.
    /// </summary>
    /// <param name="userId">the ID of the contributor/user</param>
    /// <param name="projectId">the ID of the project</param>
    /// <returns>True when the user is a contributor to the project.</returns>
    public async Task<bool> StatusAsync(string userId, int projectId)
    {
        return await _db.Contributors.AnyAsync(c => c.UserId == userId && c.ProjectId == projectId);
    }

    /// <summary>
    /// Async for updating a contributor's role.
    /// </summary>
    /// <param name="userId">The ID of the contributor/user</param>
    /// <param name="projectId">The ID of the project</param>
    /// <param name="contributorRole">The role of the user in the project (Owner or contributor)</param>
    /// <returns>True when the role was updated; otherwise false.</returns>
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