using ComputahUsahs.Models;
using ComputahUsahs.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ComputahUsahs.Controllers;

[Authorize]
/// <summary>
/// Controller for joining invitation codes with projects
/// </summary>
public class InvitationsController : Controller
{
    // Invitation repo
    private readonly IInvitationRepository _invitationRepo;
    // Contributor repo
    private readonly IContributorRepository _contributorRepo;
    // Project repo
    private readonly IProjectRepository _projectRepo;

    /// <summary>
    /// Initializes invitation, contributor, and project dependencies.
    /// </summary>
    /// <param name="invitationRepo">Repository used to read invitation codes.</param>
    /// <param name="contributorRepo">Repository used to check membership and add contributors.</param>
    /// <param name="projectRepo">Repository used to verify the invited project exists.</param>
    public InvitationsController(IInvitationRepository invitationRepo,
        IContributorRepository contributorRepo,
        IProjectRepository projectRepo)
    {
        // Invitations repo
        _invitationRepo = invitationRepo;

        // Contributor repo
        _contributorRepo = contributorRepo;

        // Project repo
        _projectRepo = projectRepo;
    }

    /// <summary>
    /// Gets the authenticated user's identity claim, or null when unavailable.
    /// </summary>
    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    [HttpPost]
    [ValidateAntiForgeryToken]
    /// <summary>
    /// Joins the current user to a project using an invitation code
    /// </summary>
    /// <param name="code">The invitation code supplied by the user</param>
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

        return RedirectToAction("Details", "Projects", new { id = invitation.ProjectId });
    }
}