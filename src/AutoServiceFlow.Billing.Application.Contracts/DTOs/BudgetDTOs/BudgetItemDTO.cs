namespace AutoServiceFlow.Billing.Application.Contracts.DTOs.BudgetDTOs;

public sealed record BudgetItemDTO(
    Guid Id,
    string Type,
    string Name,
    string Description,
    int Quantity,
    decimal UnitPrice,
    decimal TotalPrice);

