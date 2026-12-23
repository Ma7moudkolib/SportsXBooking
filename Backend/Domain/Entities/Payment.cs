using Domain.Enums;

namespace Domain.Entities
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public int BookingId { get; set; }

        public PaymentMethod Method { get; set; }
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

        public decimal Amount { get; set; }
        public string Currency { get; set; } = "EGY";

        public string? Provider { get; set; }
        public string ProviderOrderId { get; set; } = null!;
        public string? ProviderCaptureId { get; set; }
        public string? PayerEmail { get; set; }
        public decimal? ProviderAmount { get; set; }        // what PayPal actually charges (USD)
        public string? ProviderCurrency { get; set; }
        public string? RawResponse { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? PaidAt { get; set; }

        public Booking Booking { get; set; } = null!;
    }
}
