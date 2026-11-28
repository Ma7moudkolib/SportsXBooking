using System.ComponentModel.DataAnnotations;

namespace Application.DataTransferObjects.Review
{
    public class CreateReviewDto
    {
        public required int PlaygroundId { get; set; }
        [Range(1, 5)]  
        public required int Rating { get; set; }
        public string? Comment { get; set; }
    }
}
