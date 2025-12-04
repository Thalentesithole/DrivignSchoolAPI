using System.ComponentModel.DataAnnotations;

namespace DrivingSchool.API.Models
{
    public class Payment
    {
        [Key]
        public int Id { get; set; }
        public int BookingId { get; set; }
        public Booking? Booking { get; set; }
        public string ProviderReference { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime PaidAt { get; set; } = DateTime.UtcNow;
    }
}
