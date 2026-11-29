using ComputahUsahs.Data;
using ComputahUsahs.Models;
using Microsoft.EntityFrameworkCore;

namespace ComputahUsahs.Services;

/// <summary>
/// Repo for project invitations.
/// </summary>
public class InvitationRepository : IInvitationRepository
{
    private readonly ApplicationDbContext _db;

    /// <summary>
    /// Constructor for the invitation repo.
    /// </summary>
    /// <param name="db">The database context.</param>
    public InvitationRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Async for creating an invitation.
    /// </summary>
    /// <param name="invitation">The invitation to create.</param>
    /// <returns>The persisted invitation.</returns>
    public async Task<Invitation> CreateAsync(Invitation invitation)
    {
        await _db.Invitations.AddAsync(invitation);
        await _db.SaveChangesAsync();

        return invitation;
    }

    /// <summary>
    /// Async for turning off an invitation code.
    /// </summary>
    /// <param name="code">The invitation code to deactivate.</param>
    /// <returns>True when the code was found and deactivated.</returns>
    public async Task<bool> DeactiveCodeAsync(string code)
    {
        var iCode = await ReadCodeAsync(code);

        if (iCode is null)
        {
            return false;
        }

        iCode.IsActive = false;

        await _db.SaveChangesAsync();

        return true;
    }

    /// <summary>
    /// Async for deleting an invitation.
    /// </summary>
    /// <param name="id">The invitation identifier.</param>
    /// <returns>True when the invitation was found and deleted.</returns>
    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _db.Invitations.FindAsync(id);

        if(existing is null)
        {
            return false;
        }

        _db.Invitations.Remove(existing);
        await _db.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Async for reading all invitations for a project.
    /// </summary>
    /// <param name="projectId">The project identifier.</param>
    /// <returns>The project's invitations.</returns>
    public async Task<ICollection<Invitation>> ReadAllAsync(int projectId)
    {
        return await _db.Invitations.Where(i => i.ProjectId == projectId).ToListAsync();
    }

    /// <summary>
    /// Async for reading an invitation by ID.
    /// </summary>
    /// <param name="id">The invitation identifier.</param>
    /// <returns>The matching invitation, or null when it does not exist.</returns>
    public async Task<Invitation?> ReadAsync(int id)
    {
        return await _db.Invitations.Include(i => i.Project).FirstOrDefaultAsync(i => i.Id == id);
    }

    /// <summary>
    /// Async for reading an invitation by code.
    /// </summary>
    /// <param name="code">The invitation code.</param>
    /// <returns>The matching invitation, or null when it does not exist.</returns>
    public async Task<Invitation?> ReadCodeAsync(string code)
    {
        return await _db.Invitations.FirstOrDefaultAsync(i => i.Code == code);
    }
}