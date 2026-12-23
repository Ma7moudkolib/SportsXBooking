
using Application.ServiceInterfaces;
using AutoMapper;
using Domain.Entities;
using Domain.ServicesInerface;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace Application.Services
{
    public class ServiceManager : IServiceManager
    {
        private readonly Lazy<IUserService> _userService;
        private readonly Lazy<IPlaygroundService> _playgroundService;
        private readonly Lazy<IBookingService> _bookingService;
        private readonly Lazy<IReviewService> _reviewService;
        private readonly Lazy<IPaymentService> _paymentService;
        private readonly Lazy<IAuthenticationService> _authenticationService;
        private readonly Lazy<ICurrentUserService> _currentUserService;

        public ServiceManager(IRepositoryManager repositoryManager,UserManager<User> userManager
            , IMapper mapper,ILoggerManager logger,IFileStorage fileStorage 
            ,IConfiguration configuration,IHttpContextAccessor httpContextAccessor,
            IPaymentGateway paymentGateway,IOptions<PaymentOptions> options,IMemoryCache cache)
        {
            _currentUserService = new Lazy<ICurrentUserService>(() => new CurrentUserService(httpContextAccessor));
            _userService = new Lazy<IUserService>(() => new UserService(repositoryManager, mapper));
            _playgroundService = new Lazy<IPlaygroundService>(() => new PlaygroundService(repositoryManager, mapper,fileStorage));
            _bookingService = new Lazy<IBookingService>(() => new BookingService(repositoryManager, CurrentUser, mapper));
            _reviewService = new Lazy<IReviewService>(() => new ReviewService(repositoryManager, CurrentUser, mapper));
            _paymentService = new Lazy<IPaymentService>(() => new PaymentService(repositoryManager,CurrentUser,paymentGateway,options,cache ,mapper));
            _authenticationService = new Lazy<IAuthenticationService>(() => new AuthenticationService(repositoryManager, userManager, logger,configuration));
            

        }
        public IUserService User => _userService.Value;

        public IPlaygroundService Playground => _playgroundService.Value;

        public IBookingService Booking => _bookingService.Value;

        public IReviewService Review => _reviewService.Value;

        public IPaymentService Payment => _paymentService.Value;
        public IAuthenticationService Authentication => _authenticationService.Value;
        public ICurrentUserService CurrentUser => _currentUserService.Value;
    }
}
