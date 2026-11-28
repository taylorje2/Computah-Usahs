using ComputahUsahs.Models;

namespace ComputahUsahs.Services;

public interface IProjectRepository
{
    Task<Project?> ReadAsync(int id);
    Task<Project> CreateAsync(Project project);
    Task<ICollection<Project>> ReadAllForUserAsync(string userid);
    Task<bool> UpdateAsync(int id, Project project);
    Task<bool> DeleteAsync(int id);
}