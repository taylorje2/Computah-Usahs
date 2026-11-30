using ComputahUsahs.Models;
using ComputahUsahs.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ComputahUsahsAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/tickets")]
/// <summary>
/// Provides API operations for listing, retrieving, creating, updating, and deleting tickets.
/// </summary>
public class TicketsController : ControllerBase
{
    // Provides ticket persistence operations.
    private readonly ITicketRepository _repository;
    // Provides contributor membership checks.
    private readonly IContributorRepository _contributorRepo;
    // Provides project ownership and existence checks.
    private readonly IProjectRepository _projectRepo;
    // Sanitizes rich-text ticket descriptions.
    private readonly RichTextSanitizer _sanitizer;

    /// <summary>
    /// Initializes repositories and sanitization dependencies for this controller.
    /// </summary>
    /// <param name="repository">Repository used to persist ticket records.</param>
    /// <param name="contributorRepo">Repository used to verify project membership.</param>
    /// <param name="projectRepo">Repository used to verify project ownership and existence.</param>
    /// <param name="sanitizer">Sanitizer used to clean ticket descriptions.</param>
    public TicketsController(ITicketRepository repository, IContributorRepository contributorRepo, IProjectRepository projectRepo, RichTextSanitizer sanitizer)
    {
        _repository = repository;
        _contributorRepo = contributorRepo;
        _projectRepo = projectRepo;
        _sanitizer = sanitizer;
    }

    /// <summary>
    /// Gets the authenticated user's identity claim, or null when no claim is available.
    /// </summary>
    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    /// <summary>
    /// Determines whether a user can access a project as its owner or a contributor.
    /// </summary>
    /// <param name="projectId">Identifier of the project to check.</param>
    /// <param name="userId">Identity claim of the user to check, or null when unavailable.</param>
    /// <returns>True if the user owns or belongs to the project; otherwise false.</returns>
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

    [HttpGet("project/{projectId:int}")]
    /// <summary>
    /// Gets every ticket associated with an accessible project.
    /// </summary>
    /// <param name="projectId">Identifier of the project whose tickets should be returned.</param>
    /// <returns>An OK response with the tickets, or a forbidden response for unauthorized users.</returns>
    public async Task<ActionResult<ICollection<Ticket>>> GetAll(int projectId)
    {
        if (!await CanAccessProjectAsync(projectId, CurrentUserId))
        return Forbid();
        var tickets = await _repository.ReadAllAsync(projectId);
        return Ok(tickets);
    }

    [HttpGet("{id:int}", Name = "GetTicketById")]
    /// <summary>
    /// Gets one ticket when the current user may access its project.
    /// </summary>
    /// <param name="id">Identifier of the ticket to retrieve.</param>
    /// <returns>The ticket, not-found when absent, or forbidden when access is denied.</returns>
    public async Task<ActionResult<Ticket>> GetOne(int id)
    {
        var ticket = await _repository.ReadAsync(id);

        if (ticket is null)
            return NotFound();

        if (!await CanAccessProjectAsync(ticket.ProjectId, CurrentUserId))
            return Forbid();

        return Ok(ticket);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    /// <summary>
    /// Creates a new ticket after validating project and assignee access.
    /// </summary>
    /// <param name="newTicket">Ticket values supplied in the JSON request body.</param>
    /// <returns>The created ticket, forbidden for unauthorized projects, or bad request for invalid assignees.</returns>
    public async Task<ActionResult<Ticket>> Create([FromBody] Ticket newTicket)
    {
        if (!await CanAccessProjectAsync(newTicket.ProjectId, CurrentUserId))
            return Forbid();

        newTicket.Id = 0;

        newTicket.DateCreated = DateTime.UtcNow;

        newTicket.Description = _sanitizer.Sanitize(newTicket.Description);

        if (newTicket.AssignedUserId != null)
        {
            if (!await CanAccessProjectAsync(newTicket.ProjectId, newTicket.AssignedUserId))
            {
                return BadRequest("Invalid assigned user.");
            }
        }

        var created = await _repository.CreateAsync(newTicket);

        return CreatedAtRoute("GetTicketById", new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [ValidateAntiForgeryToken]
    /// <summary>
    /// Updates an existing ticket after validating access and the assigned user.
    /// </summary>
    /// <param name="id">Identifier of the ticket to update.</param>
    /// <param name="updatedTicket">Replacement ticket values supplied in the JSON request body.</param>
    /// <returns>No content on success, not-found for a missing ticket, forbidden for denied access, or bad request for an invalid assignee.</returns>
    public async Task<IActionResult> Update(int id, [FromBody] Ticket updatedTicket)
    {
        updatedTicket.Description = _sanitizer.Sanitize(updatedTicket.Description);

        var ticket = await _repository.ReadAsync(id);

        if (ticket is null)
            return NotFound();

        if (!await CanAccessProjectAsync(ticket.ProjectId, CurrentUserId))
            return Forbid();

        if (updatedTicket.AssignedUserId != null)
        {
            if (!await CanAccessProjectAsync(ticket.ProjectId, updatedTicket.AssignedUserId))
            {
                return BadRequest("Invalid assigned user.");
            }
        }
        
        var success = await _repository.UpdateAsync(id, updatedTicket);

        return success ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    [ValidateAntiForgeryToken]
    /// <summary>
    /// Deletes an existing ticket when the current user may access its project.
    /// </summary>
    /// <param name="id">Identifier of the ticket to delete.</param>
    /// <returns>No content on success, not-found for a missing ticket, or forbidden for denied access.</returns>
    public async Task<IActionResult> Delete(int id)
    {
        var ticket = await _repository.ReadAsync(id);

        if (ticket is null)
            return NotFound();

        if (!await CanAccessProjectAsync(ticket.ProjectId, CurrentUserId))
            return Forbid();

        var deleted = await _repository.DeleteAsync(id);

        return deleted ? NoContent() : NotFound();
    }
}
