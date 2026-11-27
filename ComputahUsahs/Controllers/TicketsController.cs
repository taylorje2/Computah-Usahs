using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using ComputahUsahs.Models;
using ComputahUsahs.Models.Enums;
using ComputahUsahs.Services;

namespace ComputahUsahs.Controllers;

[Authorize]
public class TicketsController : Controller
{
    private readonly ITicketRepository _ticketRepo;

    // private readonly IProjectRepository _projectRepo;
    /*Add to constructor:
        IProjectRepository projectRepo
        _projectRepo = projectRepo;*/

    public TicketsController(ITicketRepository ticketRepo)
    {
        _ticketRepo = ticketRepo;
    }

    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Ticket ticket)
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id)
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        return View();
    }
}