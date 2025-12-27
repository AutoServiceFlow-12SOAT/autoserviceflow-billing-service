namespace AutoServiceFlow.Billing.Application.Contracts.Dtos.BudgetDtos;

public sealed record AddBudgetItemDto(
    string Type,
    string Name,
    string Description,
    int Quantity,
    decimal UnitPrice);

