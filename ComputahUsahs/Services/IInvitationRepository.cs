using ComputahUsahs.Models;

namespace ComputahUsahs.Services;

/// <summary>
/// Interface for project invitation repo operations.
/// </summary>
public interface IInvitationRepository
{
    /// <summary>
    /// Async for creating an invitation.
    /// </summary>
    Task<Invitation> CreateAsync(Invitation invitation);
    /// <summary>
    /// Async for reading an invitation by ID.
    /// </summary>
    Task<Invitation?> ReadAsync(int id);
    /// <summary>
    /// Async for reading all invitations in a project.
    /// </summary>
    Task<ICollection<Invitation>> ReadAllAsync(int projectId);
    /// <summary>
    /// Async for deleting an invitation.
    /// </summary>
    Task<bool> DeleteAsync(int id);
    /// <summary>
    /// Async for reading an invitation by code.
    /// </summary>
    Task<Invitation?> ReadCodeAsync(string code);
    /// <summary>
    /// Async for turning off an invitation code.
    /// </summary>
    Task<bool> DeactiveCodeAsync(string code);
}