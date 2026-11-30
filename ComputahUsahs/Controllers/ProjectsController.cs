using System.Security.Claims;
using ComputahUsahs.Models;
using ComputahUsahs.Models.Enums;
using ComputahUsahs.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace ComputahUsahs.Controllers
{
    [Authorize]
    /// <summary>
    /// Handles project dashboard, details, creation, editing, and deletion operations.
    /// </summary>
    public class ProjectsController : Controller
    {
        // Provides project persistence operations.
        private readonly IProjectRepository _projectRepo;
        // Provides contributor membership operations.
        private readonly IContributorRepository _contributorRepo;
        // Sanitizes rich-text project descriptions.
        private readonly RichTextSanitizer _sanitizer;

        /// <summary>
        /// Initializes project, contributor, and sanitization dependencies.
        /// </summary>
        /// <param name="projectRepo">Repository used to persist projects.</param>
        /// <param name="contributorRepo">Repository used to check membership and add owners.</param>
        /// <param name="sanitizer">Sanitizer used to clean project descriptions.</param>
        public ProjectsController(IProjectRepository projectRepo, IContributorRepository contributorRepo, RichTextSanitizer sanitizer)
        {
            _projectRepo = projectRepo;
            _contributorRepo = contributorRepo;
            _sanitizer = sanitizer;
        }

        /// <summary>
        /// Gets the authenticated user's identity claim, or null when unavailable.
        /// </summary>
        private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

        /// <summary>
        /// Determines whether the current user owns or belongs to the supplied project.
        /// </summary>
        /// <param name="project">Project record to authorize.</param>
        /// <returns>True when the user owns or is a contributor to the project; otherwise false.</returns>
        private async Task<bool> CanAccessProjectAsync(Project project)
        {
            if (CurrentUserId == null)
            {
                return false;
            }
            // Check if user is owner before anything else.
            // This prevents us from going through the entire repo of contributors before finding the proj owner.
            // -SM
            if (project.OwnerId == CurrentUserId)
            {
                return true;
            }
            return await _contributorRepo.StatusAsync(CurrentUserId, project.Id);
        }

        /// <summary>
        /// Determines whether the current user is allowed to manage the supplied project.
        /// </summary>
        /// <param name="project">Project record to check against the current user.</param>
        /// <returns>True only when the current user owns the project.</returns>
        private bool IsProjectOwner(Project project)
        {
            if (CurrentUserId == null || project.OwnerId != CurrentUserId)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// Sets shared project values consumed by project-related Razor views.
        /// </summary>
        /// <param name="project">Project whose identifiers and ownership state are added to view data.</param>
        private void SetProjectViewData(Project project)
        {
            ViewData["ProjectId"] = project.Id;
            ViewData["ProjectTitle"] = project.Title;
            ViewData["IsOwner"] = IsProjectOwner(project);
        }


        /// <summary>
        /// Displays the dashboard, grouped into owned and joined projects.
        /// </summary>
        /// <returns>A view containing the user's projects or a forbidden response.</returns>
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (CurrentUserId == null)
            {
                return Forbid();
            }

            var projects = await _projectRepo.ReadAllForUserAsync(CurrentUserId);
            var model = new DashboardView
            {
                Owned = projects.Where(p => p.OwnerId == CurrentUserId).ToList(),
                Joined = projects.Where(p => p.OwnerId != CurrentUserId).ToList()
            };

            return View(model);
        }

        /// <summary>
        /// Shows details for one project when the current user may access it.
        /// </summary>
        /// <param name="id">Identifier of the project to display.</param>
        /// <returns>The project details view, not-found, or forbidden.</returns>
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var project = await _projectRepo.ReadAsync(id);
            if (project == null)
            {
                return NotFound();
            }
            if (!await CanAccessProjectAsync(project))
            {
                return Forbid();
            }
            SetProjectViewData(project);
            return View(project);
        }

        /// <summary>
        /// Shows an empty project form for creating a project.
        /// </summary>
        /// <returns>The create-project view with a new project model.</returns>
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Project());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        /// <summary>
        /// Creates a project, assigns the current user as owner, and registers that user as a contributor.
        /// </summary>
        /// <param name="project">Bound project title and description values submitted by the form.</param>
        /// <returns>The project details view when validation fails, or redirects to the new project.</returns>
        public async Task<IActionResult> Create([Bind("Title, Description")] Project project)
        {
            if (CurrentUserId == null)
            {
                return Forbid();
            }

            // These values are set by the server, so we dont need to validate.
            ModelState.Remove(nameof(Project.Owner));
            ModelState.Remove(nameof(Project.OwnerId));

            if (!ModelState.IsValid)
            {
                return View(project);
            }

            project.OwnerId = CurrentUserId;
            project.DateCreated = DateTime.UtcNow;

            // Remove unsafe markup before storing the project description.
            project.Description = _sanitizer.Sanitize(project.Description);

            await _projectRepo.CreateAsync(project);

            // Contributor Page, Ticket assignment dropdowns read from contributor tables.
            var contributor = new Contributor
            {
                ProjectId = project.Id,
                UserId = CurrentUserId,
                ContributorRole = ContributorRole.Owner
            };

            await _contributorRepo.CreateAsync(contributor);

            return RedirectToAction(nameof(Details), new { id = project.Id });
        }

        /// <summary>
        /// Shows the edit form for a project owned by the current user.
        /// </summary>
        /// <param name="id">Identifier of the project to edit.</param>
        /// <returns>The edit view, not-found, or forbidden.</returns>
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var project = await _projectRepo.ReadAsync(id);
            if (project == null)
            {
                return NotFound();
            }
            if (!IsProjectOwner(project))
            {
                return Forbid();
            }
            SetProjectViewData(project);

            return View(project);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        /// <summary>
        /// Updates a project owned by the current user.
        /// </summary>
        /// <param name="id">Identifier of the existing project.</param>
        /// <param name="project">Bound replacement title and description values.</param>
        /// <returns>The edit view for invalid input, or redirects to project details after success.</returns>
        public async Task<IActionResult> Edit(int id, [Bind("Title, Description")] Project project)
        {
            var existing = await _projectRepo.ReadAsync(id);

            if(existing == null)
            {
                return NotFound();
            }

            if (!IsProjectOwner(existing))
            {
                return Forbid();
            }

            ModelState.Remove(nameof(Project.Owner));
            ModelState.Remove(nameof(Project.OwnerId));

            if(!ModelState.IsValid)
            {
                project.Id = id;
                SetProjectViewData(existing);
                return View(project);
            }

            project.Description = _sanitizer.Sanitize(project.Description);

            await _projectRepo.UpdateAsync(id, project);

            return RedirectToAction(nameof(Details), new {id} );
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        /// <summary>
        /// Deletes a project owned by the current user.
        /// </summary>
        /// <param name="id">Identifier of the project to delete.</param>
        /// <returns>Redirects to the dashboard, or returns not-found/forbidden.</returns>
        public async Task<IActionResult> Delete(int id)
        {
            var project = await _projectRepo.ReadAsync(id);

            if(project == null)
            {
                return NotFound();
            }

            if (!IsProjectOwner(project))
            {
                return Forbid();
            }

            await _projectRepo.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
