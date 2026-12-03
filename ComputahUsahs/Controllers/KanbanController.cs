using ComputahUsahs.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ComputahUsahs.Controllers;

[Authorize]
/// <summary>
/// Controller for the Kanban page and project access.
/// </summary>
public class KanbanController : Controller
{
    // Provides ticket operations
    private readonly ITicketRepository _ticketRepo;
    // Provides project operations
    private readonly IProjectRepository _projectRepo;
    // Provides contributor operations
    private readonly IContributorRepository _contributorRepo;

    public KanbanController(ITicketRepository ticketRepo, IProjectRepository projectRepo, IContributorRepository contributorRepo)
    {
        _ticketRepo = ticketRepo;
        _projectRepo = projectRepo;
        _contributorRepo = contributorRepo;
    }

    /// <summary>
    /// Gets the authenticated user's identity claim, or null when unavailable.
    /// </summary>
    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    /// <summary>
    /// Async for checking if the current user can access the project.
    /// </summary>
    /// <param name="projectId">The project ID.</param>
    /// <returns>True if the user is allowed to access the project.</returns>
    private async Task<bool> CanAccessProjectAsync(int projectId)
    {
        if (CurrentUserId == null)
        {
            return false;
        }

        var project = await _projectRepo.ReadAsync(projectId);

        if (project == null)
        {
            return false;
        }

        if (project.OwnerId == CurrentUserId)
        {
            return true;
        }

        return await _contributorRepo.StatusAsync(CurrentUserId, projectId);
    }

    [HttpGet]
    /// <summary>
    /// Shows the Kanban page for a project.
    /// </summary>
    /// <param name="projectId">The project ID.</param>
    /// <returns>The Kanban view or a forbidden result.</returns>
    public async Task<IActionResult> Index(int projectId)
    {
        if (!await CanAccessProjectAsync(projectId))
        {
            return Forbid();
        }

        var project = await _projectRepo.ReadAsync(projectId);
        var tickets = await _ticketRepo.ReadAllAsync(projectId);
        var contributors = await _contributorRepo.ReadAllAsync(projectId);

        ViewData["ProjectId"] = projectId;
        ViewData["ProjectTitle"] = project?.Title;
        ViewData["Contributors"] = contributors;

        return View(tickets);
    }
}