using Application.DataTransferObjects;
using Application.DataTransferObjects.Booking;
using Application.DataTransferObjects.Playground;

namespace Application.ServiceInterfaces
{
    public interface IBookingService
    {
        Task<IEnumerable<BookingResponse>> GetAllBookingAsync(bool trackChanges);
        Task<BookingResponse> GetBookingByIdAsync(int id, bool trackChanges);
        Task<ServiceResponse> CreateBookingAsync(CreateBookingRequest createBooking);
        Task<ServiceResponse> CancelBookingAsync(int id,bool trackChanges);

        Task<IEnumerable<OwnerBookingResponse>> GetBookings(bool trackChanges);
        Task<OwnerBookingResponse?> GetOwnerBookingDetailsAsync(int bookingId, bool trackChanges);
        Task<ServiceResponse> ConfirmBookingAsync(int bookingId);
        Task<IEnumerable<BookingResponse>> GetBookingsByPlayer();
        Task RejectAsync(int bookingId, CancellationToken ct);
        Task ApproveAsync(int bookingId, CancellationToken ct);

    }
}
