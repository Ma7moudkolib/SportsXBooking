using Application.DataTransferObjects.Review;
using Application.ServiceInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly IServiceManager _serviceManager;
        public ReviewsController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }
        [HttpGet("playgrounds/{playgroundId}")]
        public async Task<IActionResult> GetReviewsForPlayground(int playgroundId)
        {
            var reviews = await _serviceManager.Review.GetForPlaygroundAsync(playgroundId, trackChanges: false);
            return Ok(reviews);
        }
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddReview([FromBody] CreateReviewDto review)
        {
            var createdReview = await _serviceManager.Review.AddReviewAsync(review);
            return Ok(createdReview);
        }
    }
}
