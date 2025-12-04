using System.ComponentModel.DataAnnotations;

namespace DrivingSchool.API.Models
{
    public class InstructorAvailability
    {
        [Key]
        public int Id { get; set; }
        public int InstructorId { get; set; }
        public Instructor? Instructor { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
    }
}
