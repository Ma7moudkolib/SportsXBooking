using Domain.Entities;

namespace Domain.RepositoryInterfaces
{
    public interface IBookingRepository
    {
        Task<IEnumerable<Booking>> GetBookingsByUserAsync(string userId, bool trackChanges);
        Task<IEnumerable<Booking>> GetBookingsByPlaygroundAsync(int playgroundId, bool trackChanges);
        Task<bool> IsTimeSlotAvailable(int playgroundId, DateTime date, TimeSpan start, TimeSpan end);
        Task<IEnumerable<Booking>> GetAllBookingAsync(bool trackChanges);
        Task<Booking?> GetBookingByIdAsync(int bookingId, bool trackChanges);
        void CreateBooking(Booking booking);
        void DeleteBooking(Booking booking);
        void UpdateBooking(Booking booking);

        Task<IEnumerable<Booking>> GetBookingsByOwnerAsync(string ownerId, bool trackChanges);
        Task<Booking?> GetBookingByOwnerAsync(string ownerId, int bookingId, bool trackChanges);
      //  Task<int> GetBookingsCountByOwnerAsync(int ownerId, string? status);
       // Task<Dictionary<string, int>> GetBookingStatusCountsByOwnerAsync(int ownerId);
        Task<Dictionary<string, int>> GetBookingsByMonthAsync(string ownerId);
        Task<decimal> GetRevenueByOwnerAsync(string ownerId, bool confirmedOnly);
        Task<IEnumerable<object>> GetPlaygroundStatsByOwnerAsync(string ownerId);
        Task<IEnumerable<Booking>> GetBookingsByPlayerId(string playerId);
        
    }
}
