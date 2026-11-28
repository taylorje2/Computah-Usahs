using ComputahUsahs.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ComputahUsahs.Controllers;

[Authorize]
public class KanbanController : Controller
{
    // Ticket Repo
    private readonly ITicketRepository _ticketRepo;
    private readonly IProjectRepository _projectRepo;
    private readonly IContributorRepository _contributorRepo;

    public KanbanController(ITicketRepository ticketRepo, IProjectRepository projectRepo, IContributorRepository contributorRepo)
    {
        _ticketRepo = ticketRepo;
        _projectRepo = projectRepo;
        _contributorRepo = contributorRepo;
    }

    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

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