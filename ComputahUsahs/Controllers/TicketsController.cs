using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using ComputahUsahs.Models;
using ComputahUsahs.Models.Enums;
using ComputahUsahs.Services;

namespace ComputahUsahs.Controllers;

[Authorize]
public class TicketController : Controller
{
    private readonly ITicketRepository _ticketRepo;

    // private readonly IProjectRepository _projectRepo;
    /*Add to constructor:
        IProjectRepository projectRepo
        _projectRepo = projectRepo;*/

    public TicketController(ITicketRepository ticketRepo)
    {
        _ticketRepo = ticketRepo;
    }

    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);
}