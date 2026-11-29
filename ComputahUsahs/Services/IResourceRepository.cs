using ComputahUsahs.Models;

namespace ComputahUsahs.Services;

public interface IResourceRepository
{
    /// <summary>
    /// Async for adding a resource to a project.
    /// </summary>
    /// <param name="resource">The resource to add.</param>
    /// <returns>The persisted resource.</returns>
    Task<Resource> CreateAsync(Resource resource);

    /// <summary>
    /// Async for reading a resource by ID.
    /// </summary>
    /// <param name="id">The resource identifier.</param>
    /// <returns>The matching resource, or null when it does not exist.</returns>
    Task<Resource?> ReadAsync(int id);
    Task<ICollection<Resource>> ReadAllAsync(int projectId);
    /// <summary>
    /// Async for updating a resource.
    /// </summary>
    /// <param name="oldId">The resource ID.</param>
    /// <param name="resource">The updated resource values.</param>
    /// <returns>True if the resource was updated.</returns>
    Task<bool> UpdateAsync(int oldId, Resource resource);
    /// <summary>
    /// Async for deleting a resource.
    /// </summary>
    /// <param name="id">The resource ID.</param>
    /// <returns>True if the resource was deleted.</returns>
    Task<bool> DeleteAsync(int id);
}