namespace AutoServiceFlow.Billing.Application.Contracts.Dtos.BudgetDtos;

public sealed record BudgetItemDto(
    Guid Id,
    string Type,
    string Name,
    string Description,
    int Quantity,
    decimal UnitPrice,
    decimal TotalPrice);

