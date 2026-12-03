using ComputahUsahs.Data;
using ComputahUsahs.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration.UserSecrets;

namespace ComputahUsahs.Services;

/// <summary>
/// Project repo
/// </summary>
public class ProjectRepository : IProjectRepository
{
    private readonly ApplicationDbContext _db;
    public ProjectRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Async for creating a project and saving it to the database.
    /// </summary>
    /// <param name="project">The project</param>
    /// <returns>The created project</returns>
    public async Task<Project> CreateAsync(Project project)
    {
        await _db.Projects.AddAsync(project);
        await _db.SaveChangesAsync();
        return project;
    }

    /// <summary>
    /// Async for reading a project by its ID, including its tickets and contributors.
    /// </summary>
    /// <param name="id">The project ID</param>
    /// <returns>The project, or null if not found</returns>
    public async Task<Project?> ReadAsync(int id)
    {
        return await _db.Projects.Include(p => p.Tickets).Include(p => p.Contributors).FirstOrDefaultAsync(p => p.Id == id);
    }

    /// <summary>
    /// Async for reading all projects for a specific user, including their tickets and contributors.
    /// </summary>
    /// <param name="userId">The user ID</param>
    /// <returns>The projects</returns>
    public async Task<ICollection<Project>> ReadAllForUserAsync(string userId)
    {
        return await _db.Projects
        .Include(p => p.Owner)
        .Where(p => p.OwnerId == userId || p.Contributors.Any(c => c.UserId == userId))
        .OrderByDescending(p => p.DateCreated)
        .ToListAsync();
    }

    /// <summary>
    /// Async for updating a project by its ID, including its tickets and contributors.
    /// </summary>
    /// <param name="id">The project ID</param>
    /// <param name="updatedProject">The updated project</param>
    /// <returns>True if the project was updated, false otherwise</returns>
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

    /// <summary>
    /// Async for deleting a project by its ID, including its tickets and contributors.
    /// </summary>
    /// <param name="id">The project ID</param>
    /// <returns>True if the project was deleted, false otherwise</returns>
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