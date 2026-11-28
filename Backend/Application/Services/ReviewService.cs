using Application.DataTransferObjects;
using Application.DataTransferObjects.Review;
using Application.ServiceInterfaces;
using AutoMapper;
using Domain.Entities;
using Infrastructure.Repositories;

namespace Application.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUser;
        public ReviewService(IRepositoryManager repositoryManager,ICurrentUserService currentUser ,IMapper mapper)
        {
            _mapper = mapper;
            _repositoryManager = repositoryManager;
            _currentUser = currentUser;
        }
        public async Task<ServiceResponse> AddReviewAsync(CreateReviewDto review)
        {
            var playground = await _repositoryManager.Playground.GetPlaygroundByIdAsync(review.PlaygroundId, false);
            if (playground == null)
            {
                return new ServiceResponse(false, $"Playground with id {review.PlaygroundId} not found.");
            }
            
            var reviewEntity = new Review
            {
                PlaygroundId = review.PlaygroundId,
                PlayerId = _currentUser.GetRequiredUserId(),
                Rating = review.Rating,
                Comment = review.Comment!,
                CreatedAt = DateTime.UtcNow
            };
            _repositoryManager.Review.AddReviewForPlayground(reviewEntity);
            await _repositoryManager.SaveChangesAsync();
           
            return new ServiceResponse(true, "Review added successfully");
        }

        public async Task<IEnumerable<ReviewDto>> GetForPlaygroundAsync(int playgroundId, bool trackChanges)
        {
            var reviews =await _repositoryManager.Review
                .GetReviewsForPlaygroundAsync(playgroundId, trackChanges);
      
            var reviewsDto = _mapper.Map<IEnumerable<ReviewDto>>(reviews);
            return reviewsDto;
        }
    }
}
