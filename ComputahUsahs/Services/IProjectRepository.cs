using ComputahUsahs.Models;

namespace ComputahUsahs.Services;

public interface IProjectRepository
{
    /// <summary>
    /// Async for reading a project by its ID, including its tickets and contributors.
    /// </summary>
    /// <param name="id">The project ID</param>
    /// <returns>The project, or null if not found</returns>
    Task<Project?> ReadAsync(int id);

    /// <summary>
    /// Async for updating a project by its ID, including its tickets and contributors.
    /// </summary>
    /// <param name="id">The project ID</param>
    /// <param name="updatedProject">The updated project</param>
    /// <returns>True if the project was updated, false otherwise</returns>
    Task<Project> CreateAsync(Project project);

    /// <summary>
    /// Async for reading all projects for a specific user, including their tickets and contributors.
    /// </summary>
    /// <param name="userid">The user ID</param>
    /// <returns>The projects</returns>
    Task<ICollection<Project>> ReadAllForUserAsync(string userid);

    /// <summary>
    /// Async for deleting a project by its ID, including its tickets and contributors.
    /// </summary>
    /// <param name="id">The project ID</param>
    /// <returns>True if the project was deleted, false otherwise</returns>
    Task<bool> UpdateAsync(int id, Project updatedProject);

    /// <summary>
    /// Async for deleting a project by its ID, including its tickets and contributors.
    /// </summary>
    /// <param name="id">The project ID</param>
    /// <returns>True if the project was deleted, false otherwise</returns>
    Task<bool> DeleteAsync(int id);
}