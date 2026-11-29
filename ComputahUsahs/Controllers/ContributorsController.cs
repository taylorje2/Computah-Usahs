using ComputahUsahs.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ComputahUsahs.Controllers;

[Authorize]
public class ContributorsController : Controller
{
    // Provides contributor persistence and membership operations.
    private readonly IContributorRepository _contributorRepo;

    // Provides project persistence operations.
    private readonly IProjectRepository _projectRepo;

    // Provides ticket persistence operations.
    private readonly ITicketRepository _ticketRepo;

    // Provides application configuration values.
    private readonly IConfiguration _config;

    /// <summary>
    /// Initializes the controller with its repository and configuration dependencies.
    /// </summary>
    /// <param name="contributorRepo">The contributor repository.</param>
    /// <param name="projectRepo">The project repository.</param>
    /// <param name="ticketRepo">The ticket repository.</param>
    /// <param name="config">The application configuration.</param>
    public ContributorsController(IContributorRepository contributorRepo, IProjectRepository projectRepo, ITicketRepository ticketRepo, IConfiguration config)
    {
        _contributorRepo = contributorRepo;
        _projectRepo = projectRepo;
        _ticketRepo = ticketRepo;
        _config = config;
    }

    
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
    /// Shows the contributor page for a project.
    /// </summary>
    /// <param name="projectId">The project ID.</param>
    /// <returns>The contributor view or a forbidden result.</returns>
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
    /// Removes a contributor and clears their ticket assignments.
    /// </summary>
    /// <param name="userId">The user ID to remove.</param>
    /// <param name="projectId">The project ID.</param>
    /// <returns>Redirects to the contributor page or returns an error.</returns>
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