using System.ComponentModel.DataAnnotations;

namespace DrivingSchool.API.ViewModels
{
    public class CreateBookingInputModel
    {
        [Required]
        public int CourseId { get; set; }
        public decimal Amount { get; set; }
    }
}
