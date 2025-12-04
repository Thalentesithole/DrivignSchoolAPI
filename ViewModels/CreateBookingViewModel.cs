namespace DrivingSchool.API.ViewModels
{
    public class CreateBookingViewModel
    {
        public int CourseId { get; set; }
        public string CourseTitle { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }
}
