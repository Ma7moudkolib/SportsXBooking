using Domain.Entities;

namespace Domain.RepositoryInterfaces
{
    public interface IPaymentRepository
    {
        Task<Payment?> GetPaymentByBookingIdAsync(int bookingId, bool trackChanges);
        public void AddAsync(Payment p, CancellationToken ct);
        Task<Payment?> GetByOrderIdAsync(string orderId, CancellationToken ct);
        public Task CancelPendingByBookingAsync(int bookingId, CancellationToken ct);
    }
}
