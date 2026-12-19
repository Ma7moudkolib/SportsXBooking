using Domain.Entities;
using Domain.Enums;
using Domain.RepositoryInterfaces;
using Infrastructure.DatabaseContext;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class PaymentRepository : RepositoryBase<Payment> , IPaymentRepository
    {
        public PaymentRepository(RepositoryContext repositoryContext)
            : base(repositoryContext) { }

        public async Task<Payment?> GetPaymentByBookingIdAsync(int bookingId, bool trackChanges) =>
            await FindByCondition(b=>b.BookingId == bookingId, trackChanges).SingleOrDefaultAsync();
        public void AddAsync(Payment p, CancellationToken ct) => Create(p);
        public Task<Payment?> GetByOrderIdAsync(string orderId, CancellationToken ct)
            => RepositoryContext.Payments.FirstOrDefaultAsync(x => x.ProviderOrderId == orderId, ct);

        public async Task CancelPendingByBookingAsync(int bookingId, CancellationToken ct)
        {
            var pending = await RepositoryContext.Payments
                .Where(p => p.BookingId == bookingId && p.Status == PaymentStatus.Pending)
                .ToListAsync(ct);
            foreach (var p in pending) p.Status = PaymentStatus.Cancelled;
        }
    }
    
}
