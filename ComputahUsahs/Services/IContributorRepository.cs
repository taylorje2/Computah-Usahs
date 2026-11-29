using ComputahUsahs.Models;
using ComputahUsahs.Models.Enums;

namespace ComputahUsahs.Services;

/// <summary>
/// Interface for project contributor repo operations.
/// </summary>
public interface IContributorRepository
{
    /// <summary>
    /// Async for reading all contributors in a project.
    /// </summary>
    Task<ICollection<Contributor>> ReadAllAsync(int projectId);
    /// <summary>
    /// Async for reading one contributor in a project.
    /// </summary>
    Task<Contributor?> ReadAsync(string userId, int projectId);
    /// <summary>
    /// Async for adding a contributor to a project.
    /// </summary>
    Task<Contributor> CreateAsync(Contributor contributor);
    /// <summary>
    /// Async for updating a contributor's role.
    /// </summary>
    Task<bool> UpdateRoleAsync(string userId, int projectId, ContributorRole role);
    /// <summary>
    /// Async for removing a contributor from a project.
    /// </summary>
    Task<bool> DeleteAsync(string userId, int projectId);
    /// <summary>
    /// Async for checking whether a user is a contributor.
    /// </summary>
    Task<bool> StatusAsync(string userId, int projectId);

}