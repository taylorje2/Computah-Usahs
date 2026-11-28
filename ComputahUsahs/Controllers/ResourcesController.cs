using ComputahUsahs.Models;
using ComputahUsahs.Models.Enums;
using ComputahUsahs.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ComputahUsahs.Controllers;

[Authorize]
public class ResourcesController : Controller
{
    private readonly IResourceRepository _resourceRepo;
    private readonly IProjectRepository _projectRepo;
    private readonly IContributorRepository _contributorRepo;

    public ResourcesController(IResourceRepository resourceRepo, IProjectRepository projectRepo, IContributorRepository contributorRepo)
    {
        _resourceRepo = resourceRepo;
        _projectRepo = projectRepo;
        _contributorRepo = contributorRepo;
    }

    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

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
    public async Task<IActionResult> Create([Bind("Title,Type,URL,Description,ProjectId")] Resource resource, IFormFile? file)
    {
        if (!await CanAccessProjectAsync(resource.ProjectId))
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (resource.Type == ResourceType.Link)
        {
            if (string.IsNullOrWhiteSpace(resource.URL) || (!resource.URL.StartsWith("https://", StringComparison.OrdinalIgnoreCase) && !resource.URL.StartsWith("http://", StringComparison.OrdinalIgnoreCase)))
            {
                return BadRequest("A valid HTTP or HTTPS URL is required.");
            }
        }
        else if (resource.Type == ResourceType.File)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("Please select a file.");
            }

            if (file.Length > 10 * 1024 * 1024)
            {
                return BadRequest("File cannot exceed 10 MB.");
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
            return BadRequest(ModelState);
        }

        if (existing.Type == ResourceType.Link)
        {
            if (string.IsNullOrWhiteSpace(resource.URL) || (!resource.URL.StartsWith("https://", StringComparison.OrdinalIgnoreCase) && !resource.URL.StartsWith("http://", StringComparison.OrdinalIgnoreCase)))
            {
                return BadRequest("A valid HTTP or HTTPS URL is required.");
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