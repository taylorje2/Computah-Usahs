using ComputahUsahs.Models;
using ComputahUsahs.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ComputahUsahs.Controllers;

[Authorize]
public class InvitationsController : Controller
{
    private readonly IInvitationRepository _invitationRepo;
    private readonly IContributorRepository _contributorRepo;
    private readonly IProjectRepository _projectRepo;

    public InvitationsController(IInvitationRepository invitationRepo,
        IContributorRepository contributorRepo,
        IProjectRepository projectRepo)
    {
        _invitationRepo = invitationRepo;
        _contributorRepo = contributorRepo;
        _projectRepo = projectRepo;
    }

    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Join(string code)
    {
        if (CurrentUserId == null)
        {
            return Forbid();
        }

        if (string.IsNullOrWhiteSpace(code))
        {
            return BadRequest("An invitation code is required.");
        }

        code = code.Trim().ToUpper();

        var invitation = await _invitationRepo.ReadCodeAsync(code);

        if (invitation == null || !invitation.IsActive)
        {
            return BadRequest("Invalid invitation code.");
        }

        if (invitation.ExpirationDate <= DateTime.UtcNow)
        {
            return BadRequest("Invitation code has expired.");
        }

        var project = await _projectRepo.ReadAsync(invitation.ProjectId);

        if (project == null)
        {
            return NotFound();
        }

        if (project.OwnerId == CurrentUserId || await _contributorRepo.StatusAsync(CurrentUserId, invitation.ProjectId))
        {
            return BadRequest("You are already a member of this project.");
        }

        var contributor = new Contributor
        {
            UserId = CurrentUserId,
            ProjectId = invitation.ProjectId
        };

        await _contributorRepo.CreateAsync(contributor);

        return RedirectToAction("Index", "Kanban", new { projectId = invitation.ProjectId });
    }
}