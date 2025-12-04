using DrivingSchool.API.Interfaces;
using DrivingSchool.API.Data;
using DrivingSchool.API.Models;
using Microsoft.EntityFrameworkCore;

namespace DrivingSchool.API.Implementations
{
    public class BookingService : IBookingService
    {
        private readonly ApplicationDbContext _db;
        public BookingService(ApplicationDbContext db) { _db = db; }

        public async Task<Booking> CreateBookingAsync(Booking booking)
        {
            _db.Bookings.Add(booking);
            await _db.SaveChangesAsync();
            return booking;
        }

        public async Task<IEnumerable<Booking>> GetBookingsForUserAsync(string userId)
        {
            return await _db.Bookings.Include(b => b.Course)
                                     .Where(b => b.UserId == userId)
                                     .ToListAsync();
        }
    }
}
