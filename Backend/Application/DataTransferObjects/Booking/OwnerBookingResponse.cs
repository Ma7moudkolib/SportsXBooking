using Domain.Enums;

namespace Application.DataTransferObjects.Booking
{
    public record PlayerSummaryResponse(string PlayerId, string FullName, string? PhoneNumber);

    public record OwnerBookingResponse(
    int BookingId, int PlaygroundId, string PlaygroundName, PlayerSummaryResponse Player,
    DateTime BookingDate, TimeSpan StartTime, TimeSpan EndTime,
    decimal TotalPrice, BookingStatus Status, TimeSpan? ExpiresAt,
    PaymentSummaryResponse? Payment, DateTime CreatedAt);
}
