using ComputahUsahs.Models;

namespace ComputahUsahs.Services;

public interface IResourceRepository
{
    Task<Resource> CreateAsync(Resource resource);
    Task<Resource?> ReadAsync(int id);
    Task<ICollection<Resource>> ReadAllAsync(int projectId);
    Task<bool> UpdateAsync(int oldId, Resource resource);
    Task<bool> DeleteAsync(int id);
}