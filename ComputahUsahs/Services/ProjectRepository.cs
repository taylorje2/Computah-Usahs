using ComputahUsahs.Data;
using ComputahUsahs.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration.UserSecrets;

namespace ComputahUsahs.Services;

public class ProjectRepository : IProjectRepository
{
    private readonly ApplicationDbContext _db;
    public ProjectRepository(ApplicationDbContext db)
    {
        _db = db;
    }
    public async Task<Project> CreateAsync(Project project)
    {
        await _db.Projects.AddAsync(project);
        await _db.SaveChangesAsync();
        return project;
    }
    public async Task<Project?> ReadAsync(int id)
    {
        return await _db.Projects.Include(p => p.Tickets).Include(p => p.Contributors).FirstOrDefaultAsync(p => p.Id == id);
    }
    public async Task<ICollection<Project>> ReadAllForUserAsync(string userId)
    {
        return await _db.Projects
        .Include(p => p.Owner)
        .Where(p => p.OwnerId == userId || p.Contributors.Any(c => c.UserId == userId))
        .OrderByDescending(p => p.DateCreated)
        .ToListAsync();
    }
    public async Task<bool> UpdateAsync(int id, Project updatedProject)
    {
        var projectToEdit = await ReadAsync(id);

        if(projectToEdit == null)
        {
            return false;
        }

        projectToEdit.Title = updatedProject.Title;
        projectToEdit.Description = updatedProject.Description;

        await _db.SaveChangesAsync();

        return true;
    }
    public async Task<bool> DeleteAsync(int id)
    {
        var projectToDelete = await ReadAsync(id);
        if(projectToDelete == null)
        {
            return false;
        }
        _db.Projects.Remove(projectToDelete);
        await _db.SaveChangesAsync();
        return true;

    }
}