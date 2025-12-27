namespace AutoServiceFlow.Billing.Application.Contracts.Dtos.BudgetDtos;

public sealed record BudgetListItemDto(
    Guid Id,
    string Code,
    string OrderCode,
    string ClientName,
    string VehicleDescription,
    string Status,
    decimal TotalAmount,
    DateTime CreatedAt,
    DateTime ExpiresAt);

