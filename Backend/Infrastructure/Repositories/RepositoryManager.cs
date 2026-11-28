using Domain.RepositoryInterfaces;
using Infrastructure.DatabaseContext;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.Repositories
{
    public sealed class RepositoryManager : IRepositoryManager
    {
        private readonly RepositoryContext _repositoryContext;
        private IDbContextTransaction? _tx;
        private readonly Lazy<IUserRepository> _userRepository;
        private readonly Lazy<IPlaygroundRepository> _playgroundRepository;
        private readonly Lazy<IBookingRepository> _bookingRepository;
        private readonly Lazy<IPaymentRepository> _paymentRepository;
        private readonly Lazy<IReviewRepository> _reviewRepository;
        public RepositoryManager(RepositoryContext repositoryContext)
        {
            _repositoryContext = repositoryContext;
            _userRepository = new Lazy<IUserRepository>(() => new UserRepository(_repositoryContext));
            _playgroundRepository = new Lazy<IPlaygroundRepository>(() => new PlaygroundRepository(_repositoryContext));
            _bookingRepository = new Lazy<IBookingRepository>(() => new BookingRepository(_repositoryContext));
            _paymentRepository = new Lazy<IPaymentRepository>(() => new PaymentRepository(_repositoryContext));
            _reviewRepository = new Lazy<IReviewRepository>(() => new ReviewRepository(_repositoryContext));
        }
        public IUserRepository User => _userRepository.Value;

        public IPlaygroundRepository Playground => _playgroundRepository.Value;

        public IBookingRepository Booking => _bookingRepository.Value;

        public IPaymentRepository Payment => _paymentRepository.Value;

        public IReviewRepository Review => _reviewRepository.Value;

        public Task<int> SaveChangesAsync(CancellationToken ct = default) => _repositoryContext.SaveChangesAsync(ct);

        public async Task BeginTransactionAsync(CancellationToken ct = default)
            => _tx ??= await _repositoryContext.Database.BeginTransactionAsync(ct);

        public async Task CommitAsync(CancellationToken ct = default)
        {
            await _repositoryContext.SaveChangesAsync(ct);
            if (_tx is not null) { await _tx.CommitAsync(ct); await _tx.DisposeAsync(); _tx = null; }
        }

        public async Task RollbackAsync(CancellationToken ct = default)
        {
            if (_tx is not null) { await _tx.RollbackAsync(ct); await _tx.DisposeAsync(); _tx = null; }
        }

        public async ValueTask DisposeAsync()
        {
            if (_tx is not null) await _tx.DisposeAsync();
            await _repositoryContext.DisposeAsync();
        }
    }
}
