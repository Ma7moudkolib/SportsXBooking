using Application.DataTransferObjects;
using Application.DataTransferObjects.Booking;
using Application.DataTransferObjects.Playground;
using Application.ServiceInterfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Enums;
using Infrastructure.Repositories;

namespace Application.Services
{
    public class BookingService : IBookingService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUser;
        public BookingService(IRepositoryManager repositoryManager, ICurrentUserService currentUser, IMapper mapper)
        {
            _mapper = mapper;
            _repositoryManager = repositoryManager;
            _currentUser = currentUser;
        }

        public async Task<ServiceResponse> CancelBookingAsync(int id, bool trackChanges)
        {
            var booking = await _repositoryManager.Booking.GetBookingByIdAsync(id, trackChanges);

            if (booking is null)
                return new ServiceResponse(false, $"Booking with id: {id} not found");

            booking.Cancel();
            await _repositoryManager.SaveChangesAsync();

            return new ServiceResponse(true, "Booking cancelled successfully");
        }

        public async Task<ServiceResponse> CreateBookingAsync(CreateBookingRequest createBooking)
        {
            var playground = await _repositoryManager.Playground.GetPlaygroundByIdAsync(createBooking.PlaygroundId, trackChanges: false);
            if (playground is null)
                throw new NotFoundException($"Playground with id {createBooking.PlaygroundId} not found.");

            var isAvailable = await _repositoryManager.Booking.IsTimeSlotAvailable(createBooking.PlaygroundId,
                createBooking.BookingDate, createBooking.StartTime, createBooking.EndTime);
            if (!isAvailable)
                throw new NotFoundException("The selected time slot is not available for booking.");

            var duration = createBooking.EndTime - createBooking.StartTime;

            var booking = new Booking
            {
                PlayerId = _currentUser.GetRequiredUserId(),
                PlaygroundId = createBooking.PlaygroundId,
                BookingDate = createBooking.BookingDate,
                StartTime = createBooking.StartTime,
                EndTime = createBooking.EndTime,
                TotalPrice = (decimal)duration.TotalHours * playground.PricePerHour,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _repositoryManager.Booking.CreateBooking(booking);
            await _repositoryManager.SaveChangesAsync();
            return new ServiceResponse(true, $"Booking created successfully from {createBooking.StartTime} to {createBooking.EndTime}");
        }

        public async Task<IEnumerable<BookingResponse>> GetAllBookingAsync(bool trackChanges)
        {
            var bookings = await _repositoryManager.Booking.GetAllBookingAsync(trackChanges);
            var bookingList = new List<BookingResponse>();
            foreach (var booking in bookings)
            {
                var bookingDto = new BookingResponse
                {
                    BookingId = booking.BookingId,
                    PlayerId = booking.PlayerId,
                    PlaygroundId = booking.PlaygroundId,
                    BookingDate = booking.BookingDate,
                    StartTime = booking.StartTime,
                    EndTime = booking.EndTime,
                    TotalPrice = booking.TotalPrice,
                    Status = booking.Status,
                    ExpiresAt = booking.ExpiresAt,
                    CreatedAt = booking.CreatedAt,
                    PlaygroundName = booking.Playground?.Name,
                    PlaygroundImageUrl = booking.Playground?.ImageUrl
                };
                bookingList.Add(bookingDto);
            }

            return bookingList;
        }

        public async Task<BookingResponse> GetBookingByIdAsync(int bookingId, bool trackChanges)
        {
            var booking = await _repositoryManager.Booking.GetBookingByIdAsync(bookingId, trackChanges);
            if (booking is null)
                throw new NotFoundException($"Booking with id: {bookingId} not found");

            var bookingDto = new BookingResponse
            {
                BookingId = booking.BookingId,
                PlayerId = booking.PlayerId,
                PlaygroundId = booking.PlaygroundId,
                BookingDate = booking.BookingDate,
                StartTime = booking.StartTime,
                EndTime = booking.EndTime,
                TotalPrice = booking.TotalPrice,
                Status = booking.Status,
                ExpiresAt = booking.ExpiresAt,
                CreatedAt = booking.CreatedAt,
                PlaygroundName = booking.Playground?.Name,
                PlaygroundImageUrl = booking.Playground?.ImageUrl
            };
            return bookingDto;
        }

        public async Task<IEnumerable<OwnerBookingResponse>> GetBookings(bool trackChanges)
        {
            var owner = _currentUser.GetRequiredUserId();
            var bookings = await _repositoryManager.Booking.GetBookingsByOwnerAsync(owner, trackChanges);
            var bookingList = new List<OwnerBookingResponse>();
            foreach (var booking in bookings)
            {
                var playerSummary = new PlayerSummaryResponse(booking.Player.Id, booking.Player.UserName!, booking.Player.PhoneNumber);

                var bookingDto = new OwnerBookingResponse
                (
                    BookingId: booking.BookingId,
                    PlaygroundId: booking.PlaygroundId,
                    PlaygroundName: booking.Playground.Name,
                    Player: playerSummary,
                    BookingDate: booking.BookingDate,
                    StartTime: booking.StartTime,
                    EndTime: booking.EndTime,
                    TotalPrice: booking.TotalPrice,
                    Status: booking.Status,
                    ExpiresAt: booking.ExpiresAt,
                    CreatedAt: booking.CreatedAt,
                    Payment: null
                );
                bookingList.Add(bookingDto);
            }
            return bookingList;
        }

        public async Task<OwnerBookingResponse?> GetOwnerBookingDetailsAsync(int bookingId, bool trackChanges)
        {
            var owner = _currentUser.GetRequiredUserId();
            var booking = await _repositoryManager.Booking.GetBookingByOwnerAsync(owner, bookingId, trackChanges);
            if (booking is null)
                return null;

            return _mapper.Map<OwnerBookingResponse>(booking);
        }

        public async Task<ServiceResponse> ConfirmBookingAsync(int bookingId)
        {
            var owner = _currentUser.GetRequiredUserId();
            var booking = await _repositoryManager.Booking.GetBookingByOwnerAsync(owner, bookingId, trackChanges: true);
            if (booking is null)
                return new ServiceResponse(false, "Booking not found or you do not own the associated playground.");

            booking.Confirm();
            await _repositoryManager.SaveChangesAsync();

            return new ServiceResponse(true, "Booking confirmed successfully.");
        }

        public async Task<IEnumerable<BookingResponse>> GetBookingsByPlayer()
        {
            var playerId = _currentUser.GetRequiredUserId();
            var bookings = await _repositoryManager.Booking.GetBookingsByPlayerId(playerId);
            if (bookings is null)
                throw new NotFoundException($"No bookings found for player with id: {playerId}");
            var bookingList = new List<BookingResponse>();
            foreach (var booking in bookings)
            {
                var bookingDto = new BookingResponse
                {
                    BookingId = booking.BookingId,
                    PlayerId = booking.PlayerId,
                    PlaygroundId = booking.PlaygroundId,
                    BookingDate = booking.BookingDate,
                    StartTime = booking.StartTime,
                    EndTime = booking.EndTime,
                    TotalPrice = booking.TotalPrice,
                    Status = booking.Status,
                    ExpiresAt = booking.ExpiresAt,
                    CreatedAt = booking.CreatedAt,
                    PlaygroundName = booking.Playground?.Name,
                    PlaygroundImageUrl = booking.Playground?.ImageUrl
                };
                bookingList.Add(bookingDto);
            }
            return bookingList;

        }

        public async Task ApproveAsync(int bookingId, CancellationToken ct)
        {
            var booking = await GetForOwnerAsync(bookingId, ct);
            booking.Approve();
            await _repositoryManager.SaveChangesAsync(ct);
        }

        public async Task RejectAsync(int bookingId, CancellationToken ct)
        {
            var booking = await GetForOwnerAsync(bookingId, ct);
            booking.Reject();
            await _repositoryManager.Payment.CancelPendingByBookingAsync(bookingId, ct);
            await _repositoryManager.SaveChangesAsync(ct);
        }

        private async Task<Booking> GetForOwnerAsync(int bookingId, CancellationToken ct)
        {
            var booking = await _repositoryManager.Booking.GetBookingByIdAsync(bookingId, true)
                ?? throw new NotFoundException($"Booking {bookingId} not found");
            if (booking.Playground.OwnerId != _currentUser.GetRequiredUserId()) throw new ForbiddenException("Not Available.");
            return booking;
        }


    }
}
