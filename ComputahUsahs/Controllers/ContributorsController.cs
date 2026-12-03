using ComputahUsahs.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ComputahUsahs.Controllers;

/// <summary>
/// Manages project contributors and their membership
/// </summary>
[Authorize]
public class ContributorsController : Controller
{
    // Provides contributor and membership operations
    private readonly IContributorRepository _contributorRepo;

    // Provides project operations
    private readonly IProjectRepository _projectRepo;

    // Provides ticket operations
    private readonly ITicketRepository _ticketRepo;

    // Provides application configuration values from settings
    private readonly IConfiguration _config;

    /// <summary>
    /// Initializes repositories and configuration 
    /// </summary>
    /// <param name="contributorRepo">The contributor repo</param>
    /// <param name="projectRepo">The project repo</param>
    /// <param name="ticketRepo">The ticket repo</param>
    /// <param name="config">The app configuration</param>
    public ContributorsController(IContributorRepository contributorRepo, IProjectRepository projectRepo, ITicketRepository ticketRepo, IConfiguration config)
    {
        _contributorRepo = contributorRepo;
        _projectRepo = projectRepo;
        _ticketRepo = ticketRepo;
        _config = config;
    }

    /// <summary>
    /// Gets the authenticated user's identity claim, or null when unavailable.
    /// </summary>
    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    /// <summary>
    /// Async for checking if the current user can access the project.
    /// </summary>
    /// <param name="projectId">The project ID</param>
    /// <returns>True if the user is allowed to access the project</returns>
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
    /// Shows the contributor page for a project
    /// </summary>
    /// <param name="projectId">The project ID</param>
    /// <returns>The contributor view or a forbidden result</returns>
    public async Task<IActionResult> Index(int projectId)
    {
        if (!await CanAccessProjectAsync(projectId))
        {
            return Forbid();
        }

        var project = await _projectRepo.ReadAsync(projectId);
        var contributors = await _contributorRepo.ReadAllAsync(projectId);

        ViewData["ProjectId"] = projectId;
        ViewData["ProjectTitle"] = project?.Title;
        ViewData["IsOwner"] = project?.OwnerId == CurrentUserId;

        ViewData["ApiBase"] = _config["InvitationApi:BaseAddress"];
        
        return View(contributors);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    /// <summary>
    /// Removes a contributor and clears their ticket assignments
    /// </summary>
    /// <param name="userId">The user ID to remove</param>
    /// <param name="projectId">The project ID</param>
    /// <returns>Redirects to the contributor page or returns an error</returns>
    public async Task<IActionResult> Delete(string userId, int projectId)
    {
        var project = await _projectRepo.ReadAsync(projectId);

        if (project == null)
        {
            return NotFound();
        }

        if (project.OwnerId != CurrentUserId)
        {
            return Forbid();
        }

        if (userId == project.OwnerId)
        {
            return BadRequest("Cannot remove the project owner.");
        }
        
        var tickets = await _ticketRepo.ReadAllAsync(projectId);

        // Unassign the contributor's tickets before removing their membership
        foreach (var ticket in tickets)
        {
            if (ticket.AssignedUserId == userId)
            {
                await _ticketRepo.AssignUserAsync(ticket.Id, null);
            }
        }
        
        await _contributorRepo.DeleteAsync(userId, projectId);

        return RedirectToAction("Index", new { projectId });
    }
}