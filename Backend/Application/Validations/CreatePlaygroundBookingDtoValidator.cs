
using Application.DataTransferObjects.Booking;
using FluentValidation;
using System.Net.NetworkInformation;

namespace Application.Validations
{
    public sealed class CreatePlaygroundBookingDtoValidator : AbstractValidator<CreatePlaygroundBookingDto>
    {
        public CreatePlaygroundBookingDtoValidator()
        {
            RuleFor(x => x.PlaygroundId)
                .NotEmpty()
                .WithMessage("Playground ID is required.");

            RuleFor(x => x.BookingDate)
                .NotEmpty()
                .WithMessage("Booking date is required.")
                .Must(date => date >= DateTime.UtcNow)
                .WithMessage("Booking date cannot be in the past.");

            RuleFor(x => x.StartTime)
                .NotEmpty()
                .WithMessage("Start time is required.")
                .Must((dto, startTime) =>
                {
                    // If booking is today, prevent booking a start time that has already passed
                    if (dto.BookingDate != DateTime.UtcNow)
                        return true;

                    var nowUtc = TimeOnly.FromDateTime(DateTime.UtcNow).ToTimeSpan();
                    return startTime > nowUtc;
                })
                .WithMessage("Start time must be in the future for today's bookings.")
                .Must((dto, startTime) => IsValidDuration(startTime, dto.EndTime))
                .WithMessage("End time must be after start time.");

            RuleFor(x => x.PlayerCount)
                .InclusiveBetween(1, 50)
                .When(x => x.PlayerCount.HasValue)
                .WithMessage("Player count must be between 1 and 50.");

            RuleFor(x => x.Notes)
                .MaximumLength(500)
                .When(x => !string.IsNullOrWhiteSpace(x.Notes))
                .WithMessage("Notes cannot exceed 500 characters.");

            RuleFor(x => x.PromoCode)
                .MaximumLength(50)
                .Matches("^[A-Za-z0-9_-]+$")
                .When(x => !string.IsNullOrWhiteSpace(x.PromoCode))
                .WithMessage("Promo code contains invalid characters.");

        }
        private bool IsValidDuration(TimeSpan startTime, TimeSpan endTime)
        {
            return endTime > startTime;
        }
    }
}
