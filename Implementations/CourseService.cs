using DrivingSchool.API.Interfaces;
using DrivingSchool.API.Data;
using DrivingSchool.API.Models;
using Microsoft.EntityFrameworkCore;

namespace DrivingSchool.API.Implementations
{
    public class CourseService : ICourseService
    {
        private readonly ApplicationDbContext _db;
        public CourseService(ApplicationDbContext db) { _db = db; }

        public async Task<IEnumerable<Course>> GetAllAsync()
        {
            return await _db.Courses.ToListAsync();
        }

        public async Task<Course?> GetByIdAsync(int id)
        {
            return await _db.Courses.FindAsync(id);
        }
    }
}
