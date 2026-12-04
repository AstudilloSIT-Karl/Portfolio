
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Portfolio.Models;
using Portfolio.Repositories;
using Portfolio.Services;

namespace Portfolio.Controllers
{
    public class ProjectController : Controller
    {
        private readonly IProjectRepository _projectRepository;
        private readonly ICourseRepository _courseRepository;
        private readonly SupabaseStorageService _storageService;

        public ProjectController(
            IProjectRepository projectRepository,
            ICourseRepository courseRepository,
            SupabaseStorageService storageService)
        {
            _projectRepository = projectRepository;
            _courseRepository = courseRepository;
            _storageService = storageService;
        }

        // GET: Project
        // PUBLIC: Visitors can view activities.
        public async Task<IActionResult> Index()
        {
            var projects = await _projectRepository.GetAllAsync();
            return View(projects);
        }

        // GET: Project/Details/5
        // PUBLIC: Visitors can view activity details.
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
                return NotFound();

            var project = await _projectRepository.GetByIdAsync(id.Value);

            if (project == null)
                return NotFound();

            return View(project);
        }

        // GET: Project/Create
        [Authorize]
        public async Task<IActionResult> Create()
        {
            await LoadCourses();
            return View();
        }

        // POST: Project/Create
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            Project project,
            IFormFile? image)
        {
            ValidateActivityFields(project);

            if (!ModelState.IsValid)
            {
                await LoadCourses(project.CourseId);
                return View(project);
            }

            try
            {
                await _projectRepository.AddAsync(project);

                if (image != null && image.Length > 0)
                {
                    var imageUrl =
                        await _storageService.UploadImageAsync(image);

                    var projectImage = new ProjectImage
                    {
                        ProjectId = project.ProjectId,
                        ImageUrl = imageUrl
                    };

                    await _projectRepository.AddImageAsync(projectImage);
                }

                TempData["Success"] = "Activity added successfully!";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(
                    "",
                    "Unable to save activity or upload image: " + ex.Message);

                await LoadCourses(project.CourseId);
                return View(project);
            }
        }

        // GET: Project/Edit/5
        [Authorize]
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null)
                return NotFound();

            var project = await _projectRepository.GetByIdAsync(id.Value);

            if (project == null)
                return NotFound();

            await LoadCourses(project.CourseId);
            return View(project);
        }

        // POST: Project/Edit/5
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, Project project)
        {
            if (id != project.ProjectId)
                return NotFound();

            ValidateActivityFields(project);

            if (!ModelState.IsValid)
            {
                await LoadCourses(project.CourseId);
                return View(project);
            }

            await _projectRepository.UpdateAsync(project);

            TempData["Success"] = "Activity updated successfully!";

            return RedirectToAction(nameof(Index));
        }

        // GET: Project/Delete/5
        [Authorize]
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null)
                return NotFound();

            var project = await _projectRepository.GetByIdAsync(id.Value);

            if (project == null)
                return NotFound();

            return View(project);
        }

        // POST: Project/Delete/5
        [Authorize]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            await _projectRepository.DeleteAsync(id);

            TempData["Success"] = "Activity deleted successfully!";

            return RedirectToAction(nameof(Index));
        }

        // Validate Category and Academic Period
        private void ValidateActivityFields(Project project)
        {
            if (project.Category != "Lecture" &&
                project.Category != "Laboratory")
            {
                ModelState.AddModelError(
                    nameof(project.Category),
                    "Please select Lecture or Laboratory."
                );
            }

            if (project.Period != "Prelims" &&
                project.Period != "Midterms" &&
                project.Period != "Finals")
            {
                ModelState.AddModelError(
                    nameof(project.Period),
                    "Please select Prelims, Midterms, or Finals."
                );
            }
        }

        private async Task LoadCourses(long? selectedCourseId = null)
        {
            var courses = await _courseRepository.GetAllAsync();

            ViewBag.Courses = new SelectList(
                courses,
                "CourseId",
                "CourseName",
                selectedCourseId
            );
        }
    }
}
