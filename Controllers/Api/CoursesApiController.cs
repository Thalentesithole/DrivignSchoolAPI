using Microsoft.AspNetCore.Mvc;
using DrivingSchool.API.Interfaces;
using DrivingSchool.API.Models;

namespace DrivingSchool.API.Controllers.Api
{
    [ApiController]
    [Route("api/courses")]
    public class CoursesApiController : ControllerBase
    {
        private readonly ICourseService _courseService;
        public CoursesApiController(ICourseService courseService) { _courseService = courseService; }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var courses = await _courseService.GetAllAsync();
            return Ok(courses);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var course = await _courseService.GetByIdAsync(id);
            if (course == null) return NotFound();
            return Ok(course);
        }
    }
}
