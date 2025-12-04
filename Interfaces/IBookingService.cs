using DrivingSchool.API.Models;

namespace DrivingSchool.API.Interfaces
{
    public interface IBookingService
    {
        Task<Booking> CreateBookingAsync(Booking booking);
        Task<IEnumerable<Booking>> GetBookingsForUserAsync(string userId);
    }
}
