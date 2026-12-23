using Application.DataTransferObjects.Payment;
using Application.ServiceInterfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Domain.ServicesInerface;
using Infrastructure.Repositories;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using System.Collections.Concurrent;
using System.Net.NetworkInformation;

namespace Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly IPaymentGateway _gateway;
        private readonly IMemoryCache _cache;
        private readonly ICurrentUserService _currentUser;
        private static readonly ConcurrentDictionary<string, SemaphoreSlim> Locks = new();
        private readonly IOptions<PaymentOptions> options;
        public PaymentService(IRepositoryManager repositoryManager,ICurrentUserService currentUser,
            IPaymentGateway gateway,IOptions<PaymentOptions> options,IMemoryCache cache ,IMapper mapper)
        {
            _mapper = mapper;
            _repositoryManager = repositoryManager;
            _gateway = gateway;
            _cache = cache;
            _currentUser = currentUser;
            this.options = options;
        }

        public async Task<GetPaymentDto> GetPaymentByBookingIdAsync(int bookingId, bool trackChanges)
        {
            var bookingIdExists = await _repositoryManager.Booking.GetBookingByIdAsync(bookingId, trackChanges);
            if (bookingIdExists == null)
                throw new NotFoundException($"Booking with id: {bookingId} does not exist.");

            var paymentEntity = await _repositoryManager.Payment.GetPaymentByBookingIdAsync(bookingId, trackChanges);
            var paymentDto = _mapper.Map<GetPaymentDto>(paymentEntity);
            return paymentDto;
        }
        public async Task<PayPalOrderResult> CreatePaymentAsync(int bookingId, CancellationToken ct)
        {
            var booking = await GetOwnedPendingBookingAsync(bookingId, ct);

            var usd = Math.Round(booking.TotalPrice / options.Value.EgpPerUsd, 2, MidpointRounding.AwayFromZero);
            var order = await _gateway.CreateOrderAsync(usd, options.Value.ProviderCurrency, $"booking-{bookingId}", ct);

            await _repositoryManager.Payment.CancelPendingByBookingAsync(bookingId, ct); // stale attempts
            _repositoryManager.Payment.AddAsync(new Payment
            {
                BookingId = bookingId,
                Method = PaymentMethod.PayPal,
                Amount = booking.TotalPrice,
                Currency = "EGP",
                ProviderAmount = usd,
                ProviderCurrency = options.Value.ProviderCurrency,
                ProviderOrderId = order.OrderId
            }, ct);
            await _repositoryManager.SaveChangesAsync(ct);
            return order;
        }

        public async Task<bool> CapturePaymentAsync(string orderId, CancellationToken ct)
        {
            var cacheKey = $"payment:captured:{orderId}";
            var gate = Locks.GetOrAdd(orderId, _ => new SemaphoreSlim(1, 1));

            await gate.WaitAsync(ct);
            try
            {
                // already captured recently → no second call to PayPal
                if (_cache.TryGetValue(cacheKey, out _)) return true;

                var payment = await _repositoryManager.Payment.GetByOrderIdAsync(orderId, ct)
                    ?? throw new NotFoundException("Payment not found");

                var result = await _gateway.CaptureOrderAsync(orderId, ct);

                await _repositoryManager.BeginTransactionAsync(ct);
                try
                {
                    payment.ProviderCaptureId = result.CaptureId;
                    payment.PayerEmail = result.PayerEmail;
                    payment.RawResponse = result.RawJson;
                    payment.Status = result.Success ? PaymentStatus.Completed : PaymentStatus.Failed;

                    if (result.Success)
                    {
                        payment.PaidAt = DateTime.UtcNow;
                        var booking = await _repositoryManager.Booking.GetBookingByIdAsync(payment.BookingId, false)!;
                       // booking!.Confirm();
                    }

                    await _repositoryManager.CommitAsync(ct);
                }
                catch
                {
                    await _repositoryManager.RollbackAsync(ct);
                    throw;
                }

                // cache success only, so failed attempts can be retried
                if (result.Success)
                    _cache.Set(cacheKey, true, TimeSpan.FromMinutes(30));

                return result.Success;
            }
            finally
            {
                gate.Release();
            }
        }
        public async Task PayCashAsync(int bookingId, CancellationToken ct)
        {
            var booking = await GetOwnedPendingBookingAsync(bookingId, ct);

            await _repositoryManager.BeginTransactionAsync(ct);
            try
            {
                await _repositoryManager.Payment.CancelPendingByBookingAsync(bookingId, ct);
                _repositoryManager.Payment.AddAsync(new Payment
                {
                    BookingId = bookingId,
                    Method = PaymentMethod.Cash,
                    Amount = booking.TotalPrice,
                    Currency = "EGP"
                },ct);
                booking.RequestCashApproval();
                await _repositoryManager.CommitAsync(ct);
            }
            catch { await _repositoryManager.RollbackAsync(ct); throw; }
        }

        private async Task<Booking> GetOwnedPendingBookingAsync(int bookingId, CancellationToken ct)
        {
            var booking = await _repositoryManager.Booking.GetBookingByIdAsync(bookingId, false)
                ?? throw new NotFoundException($"Booking {bookingId} not found");
            if (booking.PlayerId != _currentUser.GetRequiredUserId()) throw new ForbiddenException("Not Author");
            if (booking.Status != BookingStatus.Pending)
                throw new ConflictException("This booking is not awaiting payment.");
            if (booking.ExpiresAt <= DateTime.UtcNow.TimeOfDay)
                throw new ConflictException("This booking has expired.");
            return booking;
        }
    }
}
