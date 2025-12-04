using System.ComponentModel.DataAnnotations;

namespace DrivingSchool.API.Models
{
    public class Booking
    {
        [Key]
        public int Id { get; set; }
        public int CourseId { get; set; }
        public Course? Course { get; set; }
        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }
        public DateTime BookedAt { get; set; } = DateTime.UtcNow;
        public decimal Amount { get; set; }
        public bool Paid { get; set; }
    }
}
