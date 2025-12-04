using DrivingSchool.API.Interfaces;
using DrivingSchool.API.Models;

namespace DrivingSchool.API.Implementations
{
    public class FakePaymentService : IPaymentService
    {
        private readonly Data.ApplicationDbContext _db;
        public FakePaymentService(Data.ApplicationDbContext db) { _db = db; }

        public async Task<Payment> ProcessPaymentAsync(Booking booking, decimal amount)
        {
            var payment = new Payment
            {
                BookingId = booking.Id,
                Amount = amount,
                ProviderReference = "FAKE-" + Guid.NewGuid().ToString()
            };
            _db.Payments.Add(payment);
            booking.Paid = true;
            await _db.SaveChangesAsync();
            return payment;
        }
    }
}
