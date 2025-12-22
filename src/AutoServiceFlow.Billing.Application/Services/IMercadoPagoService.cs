namespace AutoServiceFlow.Billing.Application.Services;

public interface IMercadoPagoService
{
    Task<MercadoPagoPaymentResult> CreatePaymentAsync(MercadoPagoPaymentRequest request, CancellationToken ct = default);
    Task<MercadoPagoPaymentStatus?> GetPaymentStatusAsync(string externalId, CancellationToken ct = default);
}

public record MercadoPagoPaymentRequest(
    decimal Amount,
    string Description,
    string ExternalReference,
    string PayerEmail,
    string PayerName,
    string PayerDocument,
    string PaymentMethodId,
    string NotificationUrl);

public record MercadoPagoPaymentResult(
    bool Success,
    string? PaymentId,
    string? Status,
    string? PaymentUrl,
    string? QrCode,
    string? QrCodeBase64,
    string? TicketUrl,
    string? ErrorMessage);

public record MercadoPagoPaymentStatus(
    string Id,
    string Status,
    string StatusDetail,
    decimal? TransactionAmount,
    DateTime? DateApproved);

