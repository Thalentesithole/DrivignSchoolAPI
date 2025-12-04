using Microsoft.AspNetCore.Mvc;
using DrivingSchool.API.Interfaces;
using DrivingSchool.API.Models;
using DrivingSchool.API.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace DrivingSchool.API.Controllers
{
    public class BookingsController : Controller
    {
        private readonly IBookingService _bookingService;
        private readonly ICourseService _courseService;
        private readonly IPaymentService _paymentService;
        private readonly UserManager<ApplicationUser> _userManager;

        public BookingsController(IBookingService bookingService, ICourseService courseService, IPaymentService paymentService, UserManager<ApplicationUser> userManager)
        {
            _bookingService = bookingService;
            _courseService = courseService;
            _paymentService = paymentService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Create(int courseId)
        {
            var course = await _courseService.GetByIdAsync(courseId);
            if (course == null) return NotFound();

            var vm = new CreateBookingViewModel
            {
                CourseId = course.Id,
                CourseTitle = course.Title,
                Amount = course.Price
            };
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateBookingInputModel input)
        {
            if (!ModelState.IsValid) return View(input);

            var user = await _userManager.GetUserAsync(User);
            var booking = new Booking
            {
                CourseId = input.CourseId,
                UserId = user?.Id,
                Amount = input.Amount
            };

            await _bookingService.CreateBookingAsync(booking);
            await _paymentService.ProcessPaymentAsync(booking, booking.Amount);

            return RedirectToAction(nameof(MyBookings));
        }

        public async Task<IActionResult> MyBookings()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();
            var bookings = await _bookingService.GetBookingsForUserAsync(user.Id);
            return View(bookings);
        }
    }
}
