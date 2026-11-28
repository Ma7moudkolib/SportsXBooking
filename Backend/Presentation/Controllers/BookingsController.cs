using Application.DataTransferObjects;
using Application.DataTransferObjects.Booking;
using Application.ServiceInterfaces;
using Domain.ErrorModel;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingsController : ControllerBase
    {
        private readonly IServiceManager _serviceManager;
        private readonly IValidator<CreatePlaygroundBookingDto> _createBookingValidator;
        public BookingsController(IServiceManager serviceManager , IValidator<CreatePlaygroundBookingDto> validator)
        {
            _serviceManager = serviceManager;
            _createBookingValidator = validator;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllBooking()
        {
            var bookings = await _serviceManager.Booking.GetAllBookingAsync(trackChanges: false);
            return Ok(bookings);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetBookingById(int id)
        {
            var booking = await _serviceManager.Booking.GetBookingByIdAsync(id, trackChanges: false);
            return Ok(booking);
        }
        [HttpPost]
        [Authorize(Roles = "Player,Owenr,Admin")]
        public async Task<IActionResult> CreateBooking([FromBody] CreatePlaygroundBookingDto createBooking)
        {
            var validationResult = await _createBookingValidator.ValidateAsync(createBooking);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return BadRequest(new ErrorDetails { StatusCode = 400, Message = string.Join("; ", errors) });
            }

            var booking = await _serviceManager.Booking.CreateBookingAsync(createBooking);
            if(!booking.Success)
                return BadRequest(new ErrorDetails { StatusCode = 400, Message = booking.Message });
            return Created($"api/booking", booking);
        }
        [HttpPut("{bookingId}/cancel")]
        public async Task<IActionResult> CancelBooking(int bookingId)
        {
            var result = await _serviceManager.Booking.CancelBookingAsync(bookingId, trackChanges: true);
            if (!result.Success)
                return BadRequest(new ErrorDetails { StatusCode = 400, Message = result.Message });
            return NoContent();
        }

        [HttpGet("owenr/analytics")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<IActionResult> GetOwnerAnalytics()
        {
           // var ownerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var analytics = await _serviceManager.Booking.GetBookingAnalyticsByOwnerIdAsync();
            return Ok(analytics);
        }

        [HttpGet("owner")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<IActionResult> GetOwnerBookings()
        {
            //var ownerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            //var filters = new OwnerBookingQueryParams
            //{
            //    PlaygroundId = playgroundId,
            //    Status = status,
            //    Date = date
            //};
            var bookings = await _serviceManager.Booking.GetBookings(trackChanges: false);
            if(bookings == null || !bookings.Any())
                return NotFound(new ErrorDetails { StatusCode = 404, Message = "No bookings found for the specified owner." });

            return Ok(bookings);
        }

        [HttpGet("{bookingId}/owner")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<IActionResult> GetOwnerBookingDetails(int bookingId)
        {
           // var ownerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var booking = await _serviceManager.Booking.GetOwnerBookingDetailsAsync(bookingId, trackChanges: false);
            if (booking is null)
                return NotFound(new ErrorDetails { StatusCode = 404, Message = "Booking not found." });

            return Ok(booking);
        }

        [HttpPut("{bookingId}/confirm")]
        [Authorize(Roles = "Owner,Admin")]
        public async Task<IActionResult> ConfirmBooking(int bookingId)
        {
           // var ownerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _serviceManager.Booking.ConfirmBookingAsync( bookingId);
            if(!result.Success)
                return BadRequest(new ErrorDetails { StatusCode = 400, Message = result.Message });
            return NoContent();
        }
        [HttpGet("player")]
        [Authorize(Roles = "Player,Admin")]
        public async Task<IActionResult> GetBookingsByPlayer()
        {
            var bookings = await _serviceManager.Booking.GetBookingsByPlayer();
            if (bookings == null || !bookings.Any())
                return NotFound(new ErrorDetails { StatusCode = 404, Message = "No bookings found for the specified player." });
            return Ok(bookings);
        }
    }
}
