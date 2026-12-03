using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using ComputahUsahs.Models;
using ComputahUsahs.Models.Enums;
using ComputahUsahs.Services;

namespace ComputahUsahs.Controllers;

[Authorize]
/// <summary>
/// Controller for creating, viewing, and deleting tickets.
/// </summary>
public class TicketsController : Controller
{
    // Provides ticket persistence operations.
    private readonly ITicketRepository _ticketRepo;
    // Provides project ownership and existence checks.
    private readonly IProjectRepository _projectRepo;
    // Provides contributor membership checks.
    private readonly IContributorRepository _contributorRepo;
    // Sanitizes rich-text ticket descriptions.
    private readonly RichTextSanitizer _sanitizer;
    // Supplies application configuration such as the ticket API address.
    private readonly IConfiguration _config;

    /// <summary>
    /// Constructor for the ticket, project, contributor, sanitizer, and config dependencies.
    /// </summary>
    /// <param name="ticketRepo">Repository used to persist ticket records.</param>
    /// <param name="projectRepo">Repository used to verify project existence and ownership.</param>
    /// <param name="contributorRepo">Repository used to verify project membership.</param>
    /// <param name="sanitizer">Sanitizer used to clean rich-text ticket descriptions.</param>
    /// <param name="config">Application configuration containing API connection values.</param>
    public TicketsController(ITicketRepository ticketRepo, IProjectRepository projectRepo, IContributorRepository contributorRepo, RichTextSanitizer sanitizer, IConfiguration config)
    {
        _ticketRepo = ticketRepo;
        _projectRepo = projectRepo;
        _contributorRepo = contributorRepo;
        _sanitizer = sanitizer;
        _config = config;
    }

    /// <summary>
    /// Gets the authenticated user's identity claim, or null when unavailable.
    /// </summary>
    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    /// <summary>
    /// Async for checking if a user can access a project.
    /// </summary>
    /// <param name="projectId">The project ID.</param>
    /// <param name="userId">The user ID to check.</param>
    /// <returns>True if the user can access the project.</returns>
    private async Task<bool> CanAccessProjectAsync(int projectId, string? userId)
    {
        if (userId == null)
        {
            return false;
        }

        var project = await _projectRepo.ReadAsync(projectId);

        if (project == null)
        {
            return false;
        }

        if (project.OwnerId == userId)
        {
            return true;
        }

        return await _contributorRepo.StatusAsync(userId, projectId);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    /// <summary>
    /// Creates a ticket and redirects to the project's Kanban page.
    /// </summary>
    /// <param name="ticket">The ticket form values.</param>
    /// <returns>Redirects to the Kanban page or returns an error.</returns>
    public async Task<IActionResult> Create(Ticket ticket)
    {
        if (!await CanAccessProjectAsync(ticket.ProjectId, CurrentUserId))
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            TempData["Error"] = string.Join(" ", ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage));
            return RedirectToAction("Index", "Kanban", new { projectId = ticket.ProjectId });
        }

        ticket.Id = 0;
        ticket.DateCreated = DateTime.UtcNow;
        ticket.Description = _sanitizer.Sanitize(ticket.Description);

        if (ticket.AssignedUserId != null)
        {
            if (!await CanAccessProjectAsync(ticket.ProjectId, ticket.AssignedUserId))
            {
                TempData["Error"] = "Invalid assigned user.";
                return RedirectToAction("Index", "Kanban", new { projectId = ticket.ProjectId });            }
        }

        await _ticketRepo.CreateAsync(ticket);

        return RedirectToAction("Index", "Kanban", new { projectId = ticket.ProjectId });
    }

    [HttpGet]
    /// <summary>
    /// Shows the details for one ticket.
    /// </summary>
    /// <param name="id">The ticket ID.</param>
    /// <returns>The ticket details view or an error result.</returns>
    public async Task<IActionResult> Details(int id)
    {
        var ticket = await _ticketRepo.ReadAsync(id);

        if (ticket == null)
        {
            return NotFound();
        }

        if (!await CanAccessProjectAsync(ticket.ProjectId, CurrentUserId))
        {
            return Forbid();
        }

        var contributors = await _contributorRepo.ReadAllAsync(ticket.ProjectId);

        ViewData["Contributors"] = contributors;

        ViewData["ApiBase"] = _config["TicketApi:BaseAddress"];

        return View(ticket);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    /// <summary>
    /// Deletes a ticket.
    /// </summary>
    /// <param name="id">The ticket ID.</param>
    /// <returns>Redirects to the project's Kanban page or returns an error.</returns>
    public async Task<IActionResult> Delete(int id)
    {
        var ticket = await _ticketRepo.ReadAsync(id);

        if (ticket == null)
        {
            return NotFound();
        }

        if (!await CanAccessProjectAsync(ticket.ProjectId, CurrentUserId))
        {
            return Forbid();
        }

        await _ticketRepo.DeleteAsync(id);

        return RedirectToAction("Index", "Kanban", new { projectId = ticket.ProjectId });
    }
}