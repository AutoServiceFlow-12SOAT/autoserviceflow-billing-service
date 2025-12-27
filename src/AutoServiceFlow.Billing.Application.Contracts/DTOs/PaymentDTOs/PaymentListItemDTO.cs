namespace AutoServiceFlow.Billing.Application.Contracts.Dtos.PaymentDtos;

public sealed record PaymentListItemDto(
    Guid Id,
    string Code,
    string OrderCode,
    string ClientName,
    decimal Amount,
    string Status,
    string Method,
    DateTime CreatedAt,
    DateTime? CompletedAt);

