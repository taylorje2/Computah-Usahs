using ComputahUsahs.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ComputahUsahs.Controllers;

[Authorize]
public class KanbanController : Controller
{
    // Ticket Repo
    private readonly ITicketRepository _ticketRepo;
    private readonly IConfiguration _config;

    public KanbanController(ITicketRepository ticketRepo, IConfiguration config)
    {
        _ticketRepo = ticketRepo;
        _config = config;
    }

    // Temporarily allow anonymous for kanban dev
    [HttpGet, AllowAnonymous]
    public async Task<IActionResult> Index(int projectId)
    {
        ViewData["ProjectId"] = projectId;
        ViewData["ApiBase"] = _config["TicketApi:BaseAddress"];
        var tickets = await _ticketRepo.ReadAllAsync(projectId);

        return View(tickets);
    }
}