using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    public enum PaymentStatus { Pending, Completed, Failed, Refunded }

    public class Payment
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public Booking Booking { get; set; } = null!;

        public decimal Amount { get; set; }
        public string Currency { get; set; } = "USD";
        public string Provider { get; set; } = "PayPal";

        public string ProviderOrderId { get; set; } = null!;
        public string? ProviderCaptureId { get; set; }
        public string? PayerEmail { get; set; }

        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
        public string? RawResponse { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? PaidAt { get; set; }
    }
}
