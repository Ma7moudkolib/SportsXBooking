using Application.DataTransferObjects.Payment;
using Domain.ServicesInerface;

namespace Application.ServiceInterfaces
{
    public interface IPaymentService
    {
        Task<GetPaymentDto> GetPaymentByBookingIdAsync(int bookingId, bool trackChanges);
        Task<PayPalOrderResult> CreatePaymentAsync(int bookingId, CancellationToken ct);
        public Task<bool> CapturePaymentAsync(string orderId, CancellationToken ct);
        public Task PayCashAsync(int bookingId, CancellationToken ct);

    }
}
