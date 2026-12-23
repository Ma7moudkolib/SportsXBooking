using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration
{
    public class BookingConfiguration : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            builder.Property(e => e.TotalPrice).HasPrecision(10, 2);

            builder.HasOne(b => b.Player)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.PlayerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(b => b.Playground)
                .WithMany(p => p.Bookings)
                .HasForeignKey(b => b.PlaygroundId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                new Booking
                {
                    BookingId = 1,
                    PlayerId = "b0000000-0000-4000-8000-000000000001",
                    PlaygroundId = 1,
                    BookingDate = new DateTime(2026, 2, 1, 0, 0, 0),
                    StartTime = new TimeSpan(8, 0, 0),
                    EndTime = new TimeSpan(9, 0, 0),
                    TotalPrice = 198,
                    
                    CreatedAt = new DateTime(2026, 1, 10, 10, 0, 0),
                    UpdatedAt = new DateTime(2026, 1, 10, 10, 0, 0)
                },
                new Booking
                {
                    BookingId = 2,
                    PlayerId = "b0000000-0000-4000-8000-000000000001",
                    PlaygroundId = 2,
                    BookingDate = new DateTime(2026, 2, 2, 0, 0, 0),
                    StartTime = new TimeSpan(9, 0, 0),
                    EndTime = new TimeSpan(11, 0, 0),
                    TotalPrice = 146,
                    
                    CreatedAt = new DateTime(2026, 1, 10, 10, 0, 0),
                    UpdatedAt = new DateTime(2026, 1, 10, 10, 0, 0)
                },
                new Booking
                {
                    BookingId = 3,
                    PlayerId = "b0000000-0000-4000-8000-000000000002",
                    PlaygroundId = 3,
                    BookingDate = new DateTime(2026, 2, 3, 0, 0, 0),
                    StartTime = new TimeSpan(10, 0, 0),
                    EndTime = new TimeSpan(11, 0, 0),
                    TotalPrice = 214,
                   
                    CreatedAt = new DateTime(2026, 1, 10, 10, 0, 0),
                    UpdatedAt = new DateTime(2026, 1, 10, 10, 0, 0)
                },
                new Booking
                {
                    BookingId = 4,
                    PlayerId = "b0000000-0000-4000-8000-000000000001",
                    PlaygroundId = 4,
                    BookingDate = new DateTime(2026, 2, 4, 0, 0, 0),
                    StartTime = new TimeSpan(11, 0, 0),
                    EndTime = new TimeSpan(13, 0, 0),
                    TotalPrice = 162,
                    
                    CreatedAt = new DateTime(2026, 1, 10, 10, 0, 0),
                    UpdatedAt = new DateTime(2026, 1, 10, 10, 0, 0)
                }
            );
        }
    }
}
