using AutoServiceFlow.Billing.Domain.Enums;

namespace AutoServiceFlow.Billing.Domain.Projections.PaymentProjections;

public sealed record PaymentListItemSnapshot(
    Guid Id,
    string Code,
    string OrderCode,
    string ClientName,
    decimal Amount,
    PaymentStatus Status,
    PaymentMethod Method,
    DateTime CreatedAt,
    DateTime? CompletedAt);

