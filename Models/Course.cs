using System.ComponentModel.DataAnnotations;

namespace DrivingSchool.API.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int DurationInHours { get; set; }
    }
}
