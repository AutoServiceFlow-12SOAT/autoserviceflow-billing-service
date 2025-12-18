namespace AutoServiceFlow.Billing.Application.Contracts.DTOs.PaymentDTOs;

public sealed record PaymentResponseDTO(
    Guid Id,
    string Code,
    Guid BudgetId,
    string BudgetCode,
    Guid OrderId,
    string OrderCode,
    Guid ClientId,
    string ClientName,
    decimal Amount,
    string Status,
    string Method,
    string? ExternalId,
    string? ExternalUrl,
    string? FailureReason,
    DateTime CreatedAt,
    DateTime? ProcessedAt,
    DateTime? CompletedAt);

