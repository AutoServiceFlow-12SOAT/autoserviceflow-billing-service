namespace AutoServiceFlow.Billing.Application.Contracts.DTOs.BudgetDTOs;

public sealed record BudgetListItemDTO(
    Guid Id,
    string Code,
    string OrderCode,
    string ClientName,
    string VehicleDescription,
    string Status,
    decimal TotalAmount,
    DateTime CreatedAt,
    DateTime ExpiresAt);

