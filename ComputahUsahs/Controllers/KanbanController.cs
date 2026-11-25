using ComputahUsahs.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ComputahUsahs.Controllers;

[Authorize]
public class KanbanController : Controller
{
    // Ticket Repo
    private readonly ITicketRepository _ticketRepo;

    public KanbanController(ITicketRepository ticketRepo)
    {
        _ticketRepo = ticketRepo;
    }

    // Temporarily allow anonymous for kanban dev
    [HttpGet, AllowAnonymous]
    public async Task<IActionResult> Index(int projectId)
    {
        var tickets = await _ticketRepo.ReadAllAsync(projectId);

        return View(tickets);
    }
}