using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{
    public class Playground
    {
        public int PlaygroundId { get; set; }
        public string OwnerId { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string SportType { get; set; } = string.Empty;   // Football, Tennis, Basketball...
        public decimal PricePerHour { get; set; }
        public string? ImageUrl { get; set; }                    // Cloudinary secure URL
        public bool IsAvailable { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public User Owner { get; set; } = null!;
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}

