using ComputahUsahs.Models;

namespace ComputahUsahs.Services;

public interface IInvitationRepository
{
    Task<Invitation> CreateAsync(Invitation invitation);
    Task<Invitation?> ReadAsync(int id);
    Task<ICollection<Invitation>> ReadAllAsync(int projectId);
    Task<bool> DeleteAsync(int id);
    Task<Invitation?> ReadCodeAsync(string code);
    Task<bool> DeactiveCodeAsync(string code);
}