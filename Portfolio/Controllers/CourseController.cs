
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Models;
using Portfolio.Repositories;

namespace Portfolio.Controllers
{
    [Authorize]
    public class CourseController : Controller
    {
        private readonly ICourseRepository _courseRepository;

        public CourseController(ICourseRepository courseRepository)
        {
            _courseRepository = courseRepository;
        }

        // DISPLAY ALL COURSES
        public async Task<IActionResult> Index()
        {
            var courses = await _courseRepository.GetAllAsync();
            return View(courses);
        }

        // VIEW COURSE DETAILS
        public async Task<IActionResult> Details(long id)
        {
            var course = await _courseRepository.GetByIdAsync(id);

            if (course == null)
                return NotFound();

            return View(course);
        }

        // DISPLAY CREATE FORM
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // SAVE NEW COURSE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Course course)
        {
            if (!ModelState.IsValid)
                return View(course);

            await _courseRepository.AddAsync(course);

            TempData["Success"] = "Course added successfully!";

            return RedirectToAction(nameof(Index));
        }

        // DISPLAY EDIT FORM
        [HttpGet]
        public async Task<IActionResult> Edit(long id)
        {
            var course = await _courseRepository.GetByIdAsync(id);

            if (course == null)
                return NotFound();

            return View(course);
        }

        // UPDATE COURSE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, Course course)
        {
            if (id != course.CourseId)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(course);

            var existing = await _courseRepository.GetByIdAsync(id);

            if (existing == null)
                return NotFound();

            await _courseRepository.UpdateAsync(course);

            TempData["Success"] = "Course updated successfully!";

            return RedirectToAction(nameof(Index));
        }

        // DISPLAY DELETE CONFIRMATION
        [HttpGet]
        public async Task<IActionResult> Delete(long id)
        {
            var course = await _courseRepository.GetByIdAsync(id);

            if (course == null)
                return NotFound();

            return View(course);
        }

        // DELETE COURSE
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var course = await _courseRepository.GetByIdAsync(id);

            if (course == null)
                return NotFound();

            await _courseRepository.DeleteAsync(id);

            TempData["Success"] = "Course deleted successfully!";

            return RedirectToAction(nameof(Index));
        }
    }
}
