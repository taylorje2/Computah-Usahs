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
    public class ProjectsController : Controller
    {
        private readonly IProjectRepository _projectRepo;
        private readonly IContributorRepository _contributorRepo;
        private readonly RichTextSanitizer _sanitizer;

        public ProjectsController(IProjectRepository projectRepo, IContributorRepository contributorRepo, RichTextSanitizer sanitizer)
        {
            _projectRepo = projectRepo;
            _contributorRepo = contributorRepo;
            _sanitizer = sanitizer;
        }

        private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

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

        // While we check if the user is owner in our acccess gate, this checks to see if the user is allowed to manage project.
        private bool IsProjectOwner(Project project)
        {
            if (CurrentUserId == null || project.OwnerId != CurrentUserId)
            {
                return false;
            }
            return true;
        }

        private void SetProjectViewData(Project project)
        {
            ViewData["ProjectId"] = project.Id;
            ViewData["ProjectTitle"] = project.Title;
            ViewData["IsOwner"] = IsProjectOwner(project);
        }


        // The following are the functions that make up our dashboard.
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

        // Doesnt take a project object, shows a form to create a project instead.
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Project());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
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
