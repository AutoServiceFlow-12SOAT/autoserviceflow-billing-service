namespace AutoServiceFlow.Billing.Application.Contracts.DTOs.BudgetDTOs;

public sealed record AddBudgetItemDTO(
    string Type,
    string Name,
    string Description,
    int Quantity,
    decimal UnitPrice);

