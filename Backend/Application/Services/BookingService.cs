using Application.DataTransferObjects;
using Application.DataTransferObjects.Booking;
using Application.DataTransferObjects.Playground;
using Application.ServiceInterfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Domain.RepositoryInterfaces;
using Infrastructure.Repositories;

namespace Application.Services
{
    public class BookingService : IBookingService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUser;
        public BookingService(IRepositoryManager repositoryManager,ICurrentUserService currentUser ,IMapper mapper)
        {
            _mapper = mapper;
            _repositoryManager = repositoryManager;
            _currentUser = currentUser;
        }

        public async Task<ServiceResponse> CancelBookingAsync(int id,bool trackChanges)
        {
            var booking = await _repositoryManager.Booking.GetBookingByIdAsync(id, trackChanges);
            if (booking is null)
                return new ServiceResponse(false, $"Booking with id: {id} not found");
            booking.Status = "Cancelled";
            booking.UpdatedAt = DateTime.UtcNow;
            await _repositoryManager.SaveChangesAsync();
            return new ServiceResponse(true, "Booking cancelled successfully");
        }

        public async Task<ServiceResponse> CreateBookingAsync(CreatePlaygroundBookingDto createBooking)
        {
            var playground = await _repositoryManager.Playground.GetPlaygroundByIdAsync(createBooking.PlaygroundId, trackChanges: false);
            if (playground is null)
                throw new NotFoundException($"Playground with id {createBooking.PlaygroundId} not found.");

            var isAvailable = await _repositoryManager.Booking.IsTimeSlotAvailable(createBooking.PlaygroundId,
                createBooking.BookingDate, createBooking.StartTime, createBooking.EndTime);
            if (!isAvailable)
                throw new Exception("The selected time slot is not available for booking.");

            var duration = createBooking.EndTime - createBooking.StartTime;

            var booking = new Booking
            {
                PlayerId = _currentUser.GetRequiredUserId(),
                PlaygroundId = createBooking.PlaygroundId,
                BookingDate = createBooking.BookingDate,
                StartTime = createBooking.StartTime,
                EndTime = createBooking.EndTime,
                TotalPrice = (decimal)duration.TotalHours * playground.PricePerHour,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _repositoryManager.Booking.CreateBooking(booking);
            await _repositoryManager.SaveChangesAsync();
            return new ServiceResponse(true, $"Booking created successfully from {createBooking.StartTime} to {createBooking.EndTime}");
        }

        public async Task<IEnumerable<GetBookingDto>> GetAllBookingAsync(bool trackChanges)
        {
           var bookings = await _repositoryManager.Booking.GetAllBookingAsync(trackChanges);
           var bookingsDto = _mapper.Map<IEnumerable<GetBookingDto>>(bookings);
           return bookingsDto;
        }

        public async Task<GetBookingDto> GetBookingByIdAsync(int bookingId, bool trackChanges)
        {
           var booking = await _repositoryManager.Booking.GetBookingByIdAsync(bookingId, trackChanges);
           if(booking is null)
               throw new NotFoundException($"Booking with id: {bookingId} not found");

           var bookingDto = _mapper.Map<GetBookingDto>(booking);
           return bookingDto;
        }

        public async Task<IEnumerable<GetOwnerBookingDto>> GetBookings(bool trackChanges)
        {
            var owner = _currentUser.GetRequiredUserId();
            var bookings = await _repositoryManager.Booking.GetBookingsByOwnerAsync(owner, trackChanges);
            var bookingList = new List<GetOwnerBookingDto>();
            foreach (var booking in bookings)
            {
                var bookingDto = new GetOwnerBookingDto
                {
                    BookingId = booking.BookingId,
                    PlayerId = booking.PlayerId,
                    CustomerName = booking.Player.FirstName ,
                    CustomerEmail = booking.Player.Email!,
                    PlaygroundId = booking.PlaygroundId,
                    PlaygroundName = booking.Playground.Name,
                    BookingDate = booking.BookingDate,
                    StartTime = booking.StartTime,
                    EndTime = booking.EndTime,
                    TotalPrice = booking.TotalPrice,
                    Status = booking.Status,
                    CreatedAt = booking.CreatedAt
                };
                bookingList.Add(bookingDto);
            }
            return bookingList;
        }

        public async Task<GetOwnerBookingDto?> GetOwnerBookingDetailsAsync(int bookingId, bool trackChanges)
        {
            var owner = _currentUser.GetRequiredUserId();
            var booking = await _repositoryManager.Booking.GetBookingByOwnerAsync(owner, bookingId, trackChanges);
            if (booking is null)
                return null;

            return _mapper.Map<GetOwnerBookingDto>(booking);
        }

        public async Task<ServiceResponse> ConfirmBookingAsync(int bookingId)
        {
            var owner = _currentUser.GetRequiredUserId();
            var booking = await _repositoryManager.Booking.GetBookingByOwnerAsync(owner, bookingId, trackChanges: true);
            if (booking is null)
                return new ServiceResponse(false, "Booking not found or you do not own the associated playground.");

            if (booking.Status != "Pending")
                return new ServiceResponse(false, $"Cannot confirm a booking with status '{booking.Status}'. Only pending bookings can be confirmed.");

            booking.Status = "Confirmed";
            booking.UpdatedAt = DateTime.UtcNow;
            await _repositoryManager.SaveChangesAsync();
            return new ServiceResponse(true, "Booking confirmed successfully.");
        }

        // I have to change this method
        public async Task<OwnerPlaygroundAnalyticsDto> GetBookingAnalyticsByOwnerIdAsync()
        {
            var ownerId = _currentUser.GetRequiredUserId();
            var statusCounts = await _repositoryManager.Booking.GetBookingStatusCountsByOwnerAsync(ownerId);
            var totalBookings = statusCounts.Values.Sum();
            var confirmedBookings = statusCounts.GetValueOrDefault("Confirmed", 0);
            var pendingBookings = statusCounts.GetValueOrDefault("Pending", 0);
            var cancelledBookings = statusCounts.GetValueOrDefault("Cancelled", 0);
            var cancellationRate = totalBookings > 0 ? (decimal)cancelledBookings / totalBookings * 100 : 0;

            var totalRevenue = await _repositoryManager.Booking.GetRevenueByOwnerAsync(ownerId, confirmedOnly: false);
            var confirmedRevenue = await _repositoryManager.Booking.GetRevenueByOwnerAsync(ownerId, confirmedOnly: true);

            var playgroundStatsRaw = await _repositoryManager.Booking.GetPlaygroundStatsByOwnerAsync(ownerId);
            var playgroundStats = new List<PlaygroundPerformanceDto>();
            foreach (var p in playgroundStatsRaw)
            {
                var props = p.GetType().GetProperties();
                playgroundStats.Add(new PlaygroundPerformanceDto
                {
                    PlaygroundId = (int)(props[0].GetValue(p) ?? 0),
                    PlaygroundName = (string)(props[1].GetValue(p) ?? ""),
                    SportType = (string)(props[2].GetValue(p) ?? ""),
                    TotalBookings = (int)(props[3].GetValue(p) ?? 0),
                    ConfirmedBookings = (int)(props[4].GetValue(p) ?? 0),
                    CancelledBookings = (int)(props[5].GetValue(p) ?? 0),
                    Revenue = (decimal)(props[6].GetValue(p) ?? 0m)
                });
            }

            var monthlyData = await _repositoryManager.Booking.GetBookingsByMonthAsync(ownerId);
            var bookingsByMonth = monthlyData.Select(kvp => new BookingsByMonthDto
            {
                Month = kvp.Key,
                Count = kvp.Value,
                Revenue = 0
            }).ToList();

            return new OwnerPlaygroundAnalyticsDto
            {
                TotalBookings = totalBookings,
                ConfirmedBookings = confirmedBookings,
                PendingBookings = pendingBookings,
                CancelledBookings = cancelledBookings,
                CancellationRate = Math.Round(cancellationRate, 1),
                TotalRevenue = totalRevenue,
                ConfirmedRevenue = confirmedRevenue,
                PlaygroundStats = playgroundStats,
                BookingsByMonth = bookingsByMonth
            };
        }

        public async Task<IEnumerable<GetBookingDto>> GetBookingsByPlayer()
        {
           var playerId = _currentUser.GetRequiredUserId();
            var bookings = await _repositoryManager.Booking.GetBookingsByPlayerId(playerId);
            if(bookings is null)
                throw new NotFoundException($"No bookings found for player with id: {playerId}");
            var bookingList = new List<GetBookingDto>();
            foreach (var booking in bookings)
            {
                var bookingDto = new GetBookingDto
                {
                    BookingId = booking.BookingId,
                    PlayerId = booking.PlayerId,
                    PlaygroundId = booking.PlaygroundId,
                    BookingDate = booking.BookingDate,
                    StartTime = booking.StartTime,
                    EndTime = booking.EndTime,
                    TotalPrice = booking.TotalPrice,
                    Status = booking.Status,
                };
                bookingList.Add(bookingDto);
            }
            return bookingList;

        }
    }
}
