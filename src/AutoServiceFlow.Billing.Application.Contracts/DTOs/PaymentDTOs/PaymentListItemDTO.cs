namespace AutoServiceFlow.Billing.Application.Contracts.DTOs.PaymentDTOs;

public sealed record PaymentListItemDTO(
    Guid Id,
    string Code,
    string OrderCode,
    string ClientName,
    decimal Amount,
    string Status,
    string Method,
    DateTime CreatedAt,
    DateTime? CompletedAt);

