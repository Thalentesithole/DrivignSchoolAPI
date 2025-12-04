using Microsoft.AspNetCore.Mvc;
using DrivingSchool.API.Interfaces;
using DrivingSchool.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using DrivingSchool.API.Implementations;

namespace DrivingSchool.API.Controllers.Api
{
    [ApiController]
    [Route("api/bookings")]
    public class BookingsApiController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        private readonly ICourseService _courseService;
        private readonly IPaymentService _paymentService;
        private readonly UserManager<ApplicationUser> _userManager;

        public BookingsApiController(IBookingService bookingService, ICourseService courseService, IPaymentService paymentService, UserManager<ApplicationUser> userManager)
        {
            _bookingService = bookingService;
            _courseService = courseService; 
            _paymentService = paymentService; 
            _userManager = userManager;
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = "JwtBearer")]
        public async Task<IActionResult> Create([FromBody] Booking input)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();
            input.UserId = user.Id;
            var created = await _bookingService.CreateBookingAsync(input);
            await _paymentService.ProcessPaymentAsync(created, created.Amount);
            return CreatedAtAction(nameof(GetMyBookings), new { id = created.Id }, created);
        }

        [HttpGet("my")]
        [Authorize(AuthenticationSchemes = "JwtBearer")]
        public async Task<IActionResult> GetMyBookings()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();
            var bookings = await _bookingService.GetBookingsForUserAsync(user.Id);
            return Ok(bookings);
        }
    }
}
