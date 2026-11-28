using ComputahUsahs.Models;
using ComputahUsahs.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ComputahUsahsAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/invitations")]
public class InvitationsController : ControllerBase
{
    private readonly IInvitationRepository _invitationRepo;
    private readonly IProjectRepository _projectRepo;

    public InvitationsController(IInvitationRepository invitationRepo,
        IProjectRepository projectRepo)
    {
        _invitationRepo = invitationRepo;
        _projectRepo = projectRepo;
    }

    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    [HttpPost("{projectId:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int projectId)
    {
        var project = await _projectRepo.ReadAsync(projectId);

        if (project == null)
        {
            return NotFound();
        }

        if (project.OwnerId != CurrentUserId)
        {
            return Forbid();
        }

        string code;

        do
        {
            code = Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper();
        }
        while (await _invitationRepo.ReadCodeAsync(code) != null);

        var invitation = new Invitation
        {
            ProjectId = projectId,
            Code = code
        };

        await _invitationRepo.CreateAsync(invitation);

        return Ok(new { invitation.Code });
    }
}