using ComputahUsahs.Models;
using ComputahUsahs.Data;
using Microsoft.EntityFrameworkCore;

namespace ComputahUsahs.Services;

public class ResourceRepository : IResourceRepository
{
    private readonly ApplicationDbContext _db;

    public ResourceRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Resource> CreateAsync(Resource resource)
    {
        await _db.Resources.AddAsync(resource);
        await _db.SaveChangesAsync();
        return resource;
    }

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

    public async Task<ICollection<Resource>> ReadAllAsync(int projectId)
    {
        return await _db.Resources.Where(r => r.ProjectId == projectId).ToListAsync();

    }

    public async Task<Resource?> ReadAsync(int id)
    {
        return await _db.Resources.FirstOrDefaultAsync(r => r.Id == id);
    }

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