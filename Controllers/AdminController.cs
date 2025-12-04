using Microsoft.AspNetCore.Mvc;
using DrivingSchool.API.Data;
using DrivingSchool.API.Models;

namespace DrivingSchool.API.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;
        public AdminController(ApplicationDbContext db) { _db = db; }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Seed()
        {
            if (!_db.Courses.Any())
            {
                _db.Courses.AddRange(new Course { Title = "Basic Driving", Description = "Learn to drive.", Price = 199.99M, DurationInHours = 10 },
                                     new Course { Title = "Advanced Skills", Description = "Improve skills.", Price = 299.99M, DurationInHours = 12 });
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
