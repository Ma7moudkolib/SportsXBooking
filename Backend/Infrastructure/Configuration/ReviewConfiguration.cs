using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration
{
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.HasOne(r => r.Player)
                   .WithMany(u => u.Reviews)
                   .HasForeignKey(r => r.PlayerId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Playground)
                .WithMany(p => p.Reviews)
                .HasForeignKey(r => r.PlaygroundId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(
                new Review
                {
                    ReviewId = 1,
                    PlayerId = "b0000000-0000-4000-8000-000000000002",
                    PlaygroundId = 1,
                    Rating = 4,
                    Comment = "Great experience at venue 1. Review #1",
                    IsApproved = true,
                    CreatedAt = new DateTime(2026, 2, 1, 15, 0, 0)
                },
                new Review
                {
                    ReviewId = 2,
                    PlayerId = "b0000000-0000-4000-8000-000000000002",
                    PlaygroundId = 2,
                    Rating = 5,
                    Comment = "Great experience at venue 2. Review #2",
                    IsApproved = true,
                    CreatedAt = new DateTime(2026, 2, 2, 15, 0, 0)
                },
                new Review
                {
                    ReviewId = 3,
                    PlayerId = "b0000000-0000-4000-8000-000000000002",
                    PlaygroundId = 3,
                    Rating = 3,
                    Comment = "Great experience at venue 3. Review #3",
                    IsApproved = true,
                    CreatedAt = new DateTime(2026, 2, 3, 15, 0, 0)
                },
                new Review
                {
                    ReviewId = 4,
                    PlayerId = "b0000000-0000-4000-8000-000000000002",
                    PlaygroundId = 4,
                    Rating = 4,
                    Comment = "Great experience at venue 4. Review #4",
                    IsApproved = true,
                    CreatedAt = new DateTime(2026, 2, 4, 15, 0, 0)
                }
            );
        }
    }
}
