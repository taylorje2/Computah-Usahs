using ComputahUsahs.Models;
using ComputahUsahs.Data;
using Microsoft.EntityFrameworkCore;

namespace ComputahUsahs.Services;

/// <summary>
/// Repo for project resources.
/// </summary>
public class ResourceRepository : IResourceRepository
{
    private readonly ApplicationDbContext _db;

    /// <summary>
    /// Constructor for the resource repo.
    /// </summary>
    /// <param name="db">The database context.</param>
    public ResourceRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Async for creating a resource.
    /// </summary>
    /// <param name="resource">The resource to create.</param>
    /// <returns>The persisted resource.</returns>
    public async Task<Resource> CreateAsync(Resource resource)
    {
        await _db.Resources.AddAsync(resource);
        await _db.SaveChangesAsync();
        return resource;
    }

    /// <summary>
    /// Async for deleting a resource.
    /// </summary>
    /// <param name="id">The resource identifier.</param>
    /// <returns>True when the resource was found and deleted.</returns>
    public async Task<bool> DeleteAsync(int id)
    {
        var deleteResource = await ReadAsync(id);

        if(deleteResource == null)
        {
            return false;
        }

        _db.Resources.Remove(deleteResource);
        await _db.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Async for reading all resources for a project.
    /// </summary>
    /// <param name="projectId">The project identifier.</param>
    /// <returns>The project's resources.</returns>
    public async Task<ICollection<Resource>> ReadAllAsync(int projectId)
    {
        return await _db.Resources.Where(r => r.ProjectId == projectId).ToListAsync();

    }

    /// <summary>
    /// Async for reading a resource by ID.
    /// </summary>
    /// <param name="id">The resource identifier.</param>
    /// <returns>The matching resource, or null when it does not exist.</returns>
    public async Task<Resource?> ReadAsync(int id)
    {
        return await _db.Resources.FirstOrDefaultAsync(r => r.Id == id);
    }

    /// <summary>
    /// Async for updating a resource.
    /// </summary>
    /// <param name="oldId">The identifier of the resource to update.</param>
    /// <param name="resource">The values to apply.</param>
    /// <returns>True when the resource was found and updated.</returns>
    public async Task<bool> UpdateAsync(int oldId, Resource resource)
    {
        var updatedResource = await ReadAsync(oldId);

        if (updatedResource is null)
        {
            return false;
        }

        updatedResource.Title = resource.Title;
        updatedResource.URL = resource.URL;
        updatedResource.Description = resource.Description;

        await _db.SaveChangesAsync();
        return true;
    }
}