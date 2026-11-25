using ComputahUsahs.Data;
using ComputahUsahs.Models;
using Microsoft.EntityFrameworkCore;

namespace ComputahUsahs.Services;

public class InvitationRepository : IInvitationRepository
{
    private readonly ApplicationDbContext _db;

    public InvitationRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Invitation> CreateAsync(Invitation invitation)
    {
        await _db.Invitations.AddAsync(invitation);
        await _db.SaveChangesAsync();

        return invitation;
    }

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

    public async Task<ICollection<Invitation>> ReadAllAsync(int projectId)
    {
        return await _db.Invitations.Where(i => i.ProjectId == projectId).ToListAsync();
    }

    public async Task<Invitation?> ReadAsync(int id)
    {
        return await _db.Invitations.Include(i => i.Project).FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<Invitation?> ReadCodeAsync(string code)
    {
        return await _db.Invitations.FirstOrDefaultAsync(i => i.Code == code);
    }
}