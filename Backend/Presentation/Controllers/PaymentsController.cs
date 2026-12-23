using Application.DataTransferObjects.Payment;
using Application.ServiceInterfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IServiceManager _serviceManager;
        public PaymentsController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }
        [HttpGet("{Id}")]
        public async Task<IActionResult> GetPaymentById(int id)
        {
            var payment = await _serviceManager.Payment.GetPaymentByBookingIdAsync(id, trackChanges: false);
            return Ok(payment);
        }

        [HttpPost("bookings/{bookingId:int}/create-order")]
        [ProducesResponseType(typeof(CreateOrderResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> CreateOrder(int bookingId, CancellationToken ct)
        {
            var order = await _serviceManager.Payment.CreatePaymentAsync(bookingId, ct);
            return Ok(new CreateOrderResponse(order.OrderId, order.ApprovalUrl));
        }

        [HttpPost("capture")]
        [ProducesResponseType(typeof(CaptureResponse), StatusCodes.Status200OK)]
        public async Task<IActionResult> Capture([FromBody] CaptureRequest request, CancellationToken ct)
        {
            var success = await _serviceManager.Payment.CapturePaymentAsync(request.OrderId, ct);
            return success
                ? Ok(new CaptureResponse(true, "Payment completed"))
                : BadRequest(new CaptureResponse(false, "Payment was not completed"));
        }
        [HttpPost("bookings/{bookingId:int}/pay-cash")]
        public async Task<IActionResult> PayCash(int bookingId, CancellationToken ct)
        {
            await _serviceManager.Payment.PayCashAsync(bookingId, ct);
            return NoContent();
        }
    }
}
