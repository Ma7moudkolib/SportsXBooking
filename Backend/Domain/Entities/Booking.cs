using Domain.Enums;
using Domain.Exceptions;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities
{

    public class Booking
    {
        public int BookingId { get; set; }
        public string PlayerId { get; set; }
        public int PlaygroundId { get; set; }
        public TimeSpan? ExpiresAt { get; private set; }
        public DateTime BookingDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public decimal TotalPrice { get; set; }
        public BookingStatus Status { get; private set; } = BookingStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        // Navigation
        [ForeignKey("PlayerId")]
        public User Player { get; set; }
        [ForeignKey("PlaygroundId")]
        public Playground Playground { get; set; }
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();

        public void Confirm()
        {
            if (Status != BookingStatus.Pending) throw new ConflictException("Booking is not awaiting payment.");
            Status = BookingStatus.Confirmed; ExpiresAt = null;
            UpdatedAt = DateTime.UtcNow;
        }
        public void RequestCashApproval()
        {
            if (Status != BookingStatus.Pending) throw new ConflictException("Booking is not awaiting payment.");
            Status = BookingStatus.PendingApproval;
            var deadline = DateTime.UtcNow.AddHours(12);
            ExpiresAt = deadline.TimeOfDay < StartTime ? deadline.TimeOfDay : StartTime;
        }
        public void Approve()
        {
            if (Status != BookingStatus.PendingApproval) throw new ConflictException("Booking is not awaiting approval.");
            Status = BookingStatus.Confirmed; ExpiresAt = null;
            UpdatedAt = DateTime.UtcNow;
        }
        public void Reject()
        {
            if (Status != BookingStatus.PendingApproval) throw new ConflictException("Booking is not awaiting approval.");
            Status = BookingStatus.Rejected; ExpiresAt = null;
            UpdatedAt = DateTime.UtcNow;
        }
        public void Cancel()
        {
            if (Status != BookingStatus.Pending && Status != BookingStatus.PendingApproval) throw new ConflictException("Booking cannot be cancelled at this stage.");
            Status = BookingStatus.Cancelled; ExpiresAt = null;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
