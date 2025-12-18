using AutoServiceFlow.Billing.Domain.Enums;

namespace AutoServiceFlow.Billing.Domain.Projections.BudgetProjections;

public sealed record BudgetListItemSnapshot(
    Guid Id,
    string Code,
    string OrderCode,
    string ClientName,
    string VehicleDescription,
    BudgetStatus Status,
    decimal TotalAmount,
    DateTime CreatedAt,
    DateTime ExpiresAt);

