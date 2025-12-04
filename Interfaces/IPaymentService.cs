using DrivingSchool.API.Models;

namespace DrivingSchool.API.Interfaces
{
    public interface IPaymentService
    {
        Task<Payment> ProcessPaymentAsync(Booking booking, decimal amount);
    }
}
