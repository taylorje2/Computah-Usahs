using ComputahUsahs.Models;
using ComputahUsahs.Models.Enums;
using ComputahUsahs.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ComputahUsahs.Controllers;

[Authorize]
/// <summary>
/// Controller for adding, viewing, editing, downloading, and deleting project resources.
/// </summary>
public class ResourcesController : Controller
{
    private readonly IResourceRepository _resourceRepo;
    private readonly IProjectRepository _projectRepo;
    private readonly IContributorRepository _contributorRepo;

    /// <summary>
    /// Constructor for the resource, project, and contributor repos.
    /// </summary>
    public ResourcesController(IResourceRepository resourceRepo, IProjectRepository projectRepo, IContributorRepository contributorRepo)
    {
        _resourceRepo = resourceRepo;
        _projectRepo = projectRepo;
        _contributorRepo = contributorRepo;
    }

    /// <summary>
    /// Gets the authenticated user's identity claim, or null when unavailable.
    /// </summary>
    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    /// <summary>
    /// Async for checking if the current user can access the project.
    /// </summary>
    /// <param name="projectId">The project ID.</param>
    /// <returns>True if the user is allowed to access the project.</returns>
    private async Task<bool> CanAccessProjectAsync(int projectId)
    {
        if (CurrentUserId == null)
        {
            return false;
        }

        var project = await _projectRepo.ReadAsync(projectId);

        if (project == null)
        {
            return false;
        }

        if (project.OwnerId == CurrentUserId)
        {
            return true;
        }

        return await _contributorRepo.StatusAsync(CurrentUserId, projectId);
    }

    [HttpGet]
    /// <summary>
    /// Shows the resource page for a project.
    /// </summary>
    /// <param name="projectId">The project ID.</param>
    /// <returns>The resource view or a forbidden result.</returns>
    public async Task<IActionResult> Index(int projectId)
    {
        if (!await CanAccessProjectAsync(projectId))
        {
            return Forbid();
        }

        var project = await _projectRepo.ReadAsync(projectId);
        var resources = await _resourceRepo.ReadAllAsync(projectId);

        ViewData["ProjectId"] = projectId;
        ViewData["ProjectTitle"] = project?.Title;

        return View(resources);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    /// <summary>
    /// Adds a link or file resource to a project.
    /// </summary>
    /// <param name="resource">The resource form values.</param>
    /// <param name="file">The uploaded file, if this is a file resource.</param>
    /// <returns>Redirects to the resource page or returns a validation error.</returns>
    public async Task<IActionResult> Create([Bind("Title,Type,URL,Description,ProjectId")] Resource resource, IFormFile? file)
    {
        if (!await CanAccessProjectAsync(resource.ProjectId))
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            TempData["Error"] = string.Join(" ", ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage));
            return RedirectToAction("Index", new { projectId = resource.ProjectId });
        }

        if (resource.Type == ResourceType.Link)
        {
            if (string.IsNullOrWhiteSpace(resource.URL) || (!resource.URL.StartsWith("https://", StringComparison.OrdinalIgnoreCase) && !resource.URL.StartsWith("http://", StringComparison.OrdinalIgnoreCase)))
            {
                TempData["Error"] = "A valid HTTP or HTTPS URL is required.";
                return RedirectToAction("Index", new { projectId = resource.ProjectId });
            }
        }
        else if (resource.Type == ResourceType.File)
        {
            if (file == null || file.Length == 0)
            {
                TempData["Error"] = "Please select a file.";
                return RedirectToAction("Index", new { projectId = resource.ProjectId });
            }

            if (file.Length > 10 * 1024 * 1024)
            {
                TempData["Error"] = "File cannot exceed 10 MB.";
                return RedirectToAction("Index", new { projectId = resource.ProjectId });
            }

            using var stream = new MemoryStream();

            await file.CopyToAsync(stream);

            resource.FileData = stream.ToArray();
            resource.FileName = Path.GetFileName(file.FileName);
            resource.FileSize = file.Length;
            resource.URL = null;
        }

        await _resourceRepo.CreateAsync(resource);

        return RedirectToAction("Index",
            new { projectId = resource.ProjectId });
    }

    [HttpGet]
    /// <summary>
    /// Downloads a resource file.
    /// </summary>
    /// <param name="id">The resource ID.</param>
    /// <returns>The file or an error result.</returns>
    public async Task<IActionResult> Download(int id)
    {
        var resource = await _resourceRepo.ReadAsync(id);

        if (resource == null)
        {
            return NotFound();
        }

        if (!await CanAccessProjectAsync(resource.ProjectId))
        {
            return Forbid();
        }

        if (resource.Type != ResourceType.File ||
            resource.FileData == null ||
            resource.FileName == null)
        {
            return NotFound();
        }

        return File(resource.FileData,
            "application/octet-stream", resource.FileName);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    /// <summary>
    /// Updates a resource's title, URL, or description.
    /// </summary>
    /// <param name="id">The resource ID.</param>
    /// <param name="resource">The updated resource values.</param>
    /// <returns>Redirects to the resource page or returns an error.</returns>
    public async Task<IActionResult> Edit(int id, [Bind("Title,URL,Description")] Resource resource)
    {
        var existing = await _resourceRepo.ReadAsync(id);

        if (existing == null)
        {
            return NotFound();
        }

        if (!await CanAccessProjectAsync(existing.ProjectId))
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            TempData["Error"] = string.Join(" ", ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage));
            return RedirectToAction("Index", new { projectId = existing.ProjectId });
        }

        if (existing.Type == ResourceType.Link)
        {
            if (string.IsNullOrWhiteSpace(resource.URL) || (!resource.URL.StartsWith("https://", StringComparison.OrdinalIgnoreCase) && !resource.URL.StartsWith("http://", StringComparison.OrdinalIgnoreCase)))
            {
                TempData["Error"] = "A valid HTTP or HTTPS URL is required.";
                return RedirectToAction("Index", new { projectId = existing.ProjectId });
            }
        }
        else
        {
            resource.URL = null;
        }

        await _resourceRepo.UpdateAsync(id, resource);

        return RedirectToAction("Index",
            new { projectId = existing.ProjectId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    /// <summary>
    /// Deletes a project resource.
    /// </summary>
    /// <param name="id">The resource ID.</param>
    /// <returns>Redirects to the resource page or returns an error.</returns>
    public async Task<IActionResult> Delete(int id)
    {
        var resource = await _resourceRepo.ReadAsync(id);

        if (resource == null)
        {
            return NotFound();
        }

        if (!await CanAccessProjectAsync(resource.ProjectId))
        {
            return Forbid();
        }

        await _resourceRepo.DeleteAsync(id);

        return RedirectToAction("Index",
            new { projectId = resource.ProjectId });
    }
}