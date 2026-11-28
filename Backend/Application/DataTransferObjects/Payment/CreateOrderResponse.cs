using System.ComponentModel.DataAnnotations;

namespace Application.DataTransferObjects.Payment
{
    public record CreateOrderResponse(string OrderId, string ApprovalUrl);
    public record CaptureRequest([property: Required] string OrderId);
    public record CaptureResponse(bool Success, string Message);
}
