using ComputahUsahs.Models;

namespace ComputahUsahs.Services;

public interface IProjectRepository
{
    Task<Project?> ReadAsync(int id);
}