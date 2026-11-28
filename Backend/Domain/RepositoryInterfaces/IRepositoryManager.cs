using Domain.RepositoryInterfaces;
namespace Infrastructure.Repositories
{
    public interface IRepositoryManager
    {
        IUserRepository User { get; }
        IPlaygroundRepository Playground { get; }
        IBookingRepository Booking{ get; }
        IPaymentRepository Payment { get; }
        IReviewRepository Review{ get; }
        Task<int> SaveChangesAsync(CancellationToken ct = default);
        Task BeginTransactionAsync(CancellationToken ct = default);
        Task CommitAsync(CancellationToken ct = default);
        Task RollbackAsync(CancellationToken ct = default);
    }
}
