using ComputahUsahs.Models;
using ComputahUsahs.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ComputahUsahsAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/invitations")]
/// <summary>
/// Provides API operations for creating project invitation codes.
/// </summary>
public class InvitationsController : ControllerBase
{
    // Provides invitation persistence operations.
    private readonly IInvitationRepository _invitationRepo;
    // Provides project lookup operations.
    private readonly IProjectRepository _projectRepo;

    /// <summary>
    /// Initializes the invitation and project repositories used by this controller.
    /// </summary>
    /// <param name="invitationRepo">Repository for reading and creating invitation records.</param>
    /// <param name="projectRepo">Repository for verifying that a project exists and has an owner.</param>
    public InvitationsController(IInvitationRepository invitationRepo,
        IProjectRepository projectRepo)
    {
        _invitationRepo = invitationRepo;
        _projectRepo = projectRepo;
    }

    /// <summary>
    /// Gets the authenticated user's identity claim, or null when no claim is available.
    /// </summary>
    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    /// <summary>
    /// Creates a unique, active invitation code for a project owned by the current user.
    /// </summary>
    /// <param name="projectId">Identifier of the project for which to generate an invitation.</param>
    /// <returns>
    /// An OK response containing the code, a not-found response for an unknown project,
    /// or a forbidden response when the current user does not own the project.
    /// </returns>
    [HttpPost("{projectId:int}")]
    [ValidateAntiForgeryToken]
    /// <summary>
    /// Creates a unique invitation code for a project owned by the current user.
    /// </summary>
    /// <param name="projectId">Identifier of the project for which an invitation is created.</param>
    /// <returns>An OK response with the code, not-found for a missing project, or forbidden for a non-owner.</returns>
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