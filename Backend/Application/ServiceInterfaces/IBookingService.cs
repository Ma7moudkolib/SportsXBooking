using Application.DataTransferObjects;
using Application.DataTransferObjects.Booking;
using Application.DataTransferObjects.Playground;

namespace Application.ServiceInterfaces
{
    public interface IBookingService
    {
        Task<IEnumerable<GetBookingDto>> GetAllBookingAsync(bool trackChanges);
        Task<GetBookingDto> GetBookingByIdAsync(int id, bool trackChanges);
        Task<ServiceResponse> CreateBookingAsync(CreatePlaygroundBookingDto createBooking);
        Task<ServiceResponse> CancelBookingAsync(int id,bool trackChanges);

        Task<IEnumerable<GetOwnerBookingDto>> GetBookings(bool trackChanges);
        Task<GetOwnerBookingDto?> GetOwnerBookingDetailsAsync(int bookingId, bool trackChanges);
        Task<ServiceResponse> ConfirmBookingAsync(int bookingId);
        Task<OwnerPlaygroundAnalyticsDto> GetBookingAnalyticsByOwnerIdAsync();
        Task<IEnumerable<GetBookingDto>> GetBookingsByPlayer();

    }
}
