using System.ComponentModel.DataAnnotations;

namespace DrivingSchool.API.Models
{
    public class Instructor
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Bio { get; set; }
    }
}
