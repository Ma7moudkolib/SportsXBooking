using Domain.Enums;

namespace Application.DataTransferObjects.Booking
{
    public record PaymentSummaryResponse(
    PaymentMethod Method, PaymentStatus Status, decimal Amount, string Currency, DateTime? PaidAt);

    public class BookingResponse
    {
        public int BookingId { get; set; }
        public string PlayerId { get; set; }
        public int PlaygroundId { get; set; }
        public string? PlaygroundName { get; set; }
        public string? PlaygroundImageUrl { get; set; }
        public DateTime BookingDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public decimal TotalPrice { get; set; }
        public BookingStatus Status { get; set; }
        public TimeSpan? ExpiresAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public PaymentSummaryResponse? Payment { get; set; }
    }
}
