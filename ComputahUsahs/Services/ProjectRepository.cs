using ComputahUsahs.Data;
using ComputahUsahs.Models;
using Microsoft.EntityFrameworkCore;

namespace ComputahUsahs.Services;

public class ProjectRepository : IProjectRepository
{
    private readonly ApplicationDbContext _db;

    public ProjectRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Project?> ReadAsync(int id)
    {
        return await _db.Projects
            .FirstOrDefaultAsync(p => p.Id == id);
    }
}