using Microsoft.AspNetCore.Mvc;
using DrivingSchool.API.Interfaces;
using DrivingSchool.API.ViewModels;

namespace DrivingSchool.API.Controllers
{
    public class CoursesController : Controller
    {
        private readonly ICourseService _courseService;
        public CoursesController(ICourseService courseService) { _courseService = courseService; }

        public async Task<IActionResult> Index()
        {
            var courses = await _courseService.GetAllAsync();
            return View(courses);
        }

        public async Task<IActionResult> Details(int id)
        {
            var course = await _courseService.GetByIdAsync(id);
            if (course == null) return NotFound();
            return View(course);
        }
    }
}
