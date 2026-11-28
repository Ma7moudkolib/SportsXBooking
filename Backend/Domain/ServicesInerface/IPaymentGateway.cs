
namespace Domain.ServicesInerface
{
    public record PayPalOrderResult(string OrderId, string ApprovalUrl);
    public record PayPalCaptureResult(bool Success, string? CaptureId,
        string? PayerEmail, string Status, string RawJson);

    public interface IPaymentGateway
    {
        Task<PayPalOrderResult> CreateOrderAsync(decimal amount, string currency, string reference, CancellationToken ct);
        Task<PayPalCaptureResult> CaptureOrderAsync(string orderId, CancellationToken ct);
    }
}
