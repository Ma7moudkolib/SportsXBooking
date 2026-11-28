using System.ComponentModel.DataAnnotations;

namespace Application.DataTransferObjects.Booking
{
    public class CreatePlaygroundBookingDto
    {
        public int PlaygroundId { get; init; }
        public DateTime BookingDate { get; init; }
        public TimeSpan StartTime { get; init; }
        public TimeSpan EndTime { get; init; }
        public int? PlayerCount { get; init; }
        public string? Notes { get; init; }
        public string? PromoCode { get; init; }
    }
}
