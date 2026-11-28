using ComputahUsahs.Models;
using ComputahUsahs.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ComputahUsahsAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/tickets")]
public class TicketsController : ControllerBase
{
    private readonly ITicketRepository _repository;
    private readonly IContributorRepository _contributorRepo;
    private readonly IProjectRepository _projectRepo;
    private readonly RichTextSanitizer _sanitizer;

    public TicketsController(ITicketRepository repository, IContributorRepository contributorRepo, IProjectRepository projectRepo, RichTextSanitizer sanitizer)
    {
        _repository = repository;
        _contributorRepo = contributorRepo;
        _projectRepo = projectRepo;
        _sanitizer = sanitizer;
    }
    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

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
    public async Task<ActionResult<ICollection<Ticket>>> GetAll(int projectId)
    {
        if (!await CanAccessProjectAsync(projectId, CurrentUserId))
        return Forbid();
        var tickets = await _repository.ReadAllAsync(projectId);
        return Ok(tickets);
    }

    [HttpGet("{id:int}", Name = "GetTicketById")]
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
