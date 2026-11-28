using ComputahUsahs.Models;
using ComputahUsahs.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace ComputahUsahsAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/tickets")]
public class TicketsController : ControllerBase
{
    private readonly ITicketRepository _repository;

    public TicketsController(ITicketRepository repository)
    {
        _repository = repository;
    }

    [HttpGet("project/{projectId:int}")]
    public async Task<ActionResult<ICollection<Ticket>>> GetAll(int projectId)
    {
        var tickets = await _repository.ReadAllAsync(projectId);
        return Ok(tickets);
    }

    [HttpGet("{id:int}", Name = "GetTicketById")]
    public async Task<ActionResult<Ticket>> GetOne(int id)
    {
        var ticket = await _repository.ReadAsync(id);

        return ticket is null ? NotFound() : Ok(ticket);
    }

    [HttpPost]
    public async Task<ActionResult<Ticket>> Create([FromBody] Ticket newTicket)
    {
        newTicket.Id = 0;

        var created = await _repository.CreateAsync(newTicket);

        return CreatedAtRoute("GetTicketById", new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Ticket updatedTicket)
    {
        var success = await _repository.UpdateAsync(id, updatedTicket);

        return success ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _repository.DeleteAsync(id);

        return deleted ? NoContent() : NotFound();
    }
}
