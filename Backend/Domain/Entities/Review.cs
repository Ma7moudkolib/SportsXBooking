using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    public class Review
    {
        public int ReviewId { get; set; }
        public string PlayerId { get; set; }
        public int PlaygroundId { get; set; }


        public int Rating { get; set; }          // 1..5
        public string? Comment { get; set; }
        public bool IsApproved { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public User Player { get; set; } = null!;
        public Playground Playground { get; set; } = null!;
    }
}
