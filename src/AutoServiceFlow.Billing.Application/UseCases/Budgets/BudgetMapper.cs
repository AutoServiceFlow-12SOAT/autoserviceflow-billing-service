using AutoServiceFlow.Billing.Application.Contracts.Dtos.BudgetDtos;
using AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;

namespace AutoServiceFlow.Billing.Application.UseCases.Budgets;

public static class BudgetMapper
{
    public static BudgetResponseDto ToResponse(Budget budget) => new(
        budget.Id,
        budget.Code.Value,
        budget.OrderId,
        budget.OrderCode,
        budget.ClientId,
        budget.ClientName,
        budget.ClientEmail,
        budget.VehicleId,
        budget.VehicleDescription,
        budget.Status.ToString(),
        budget.TotalAmount.Amount,
        budget.Notes,
        budget.CreatedAt,
        budget.ApprovedAt,
        budget.RejectedAt,
        budget.ExpiresAt,
        budget.Items.Select(i => new BudgetItemDto(
            i.Id,
            i.Type,
            i.Name,
            i.Description,
            i.Quantity,
            i.UnitPrice.Amount,
            i.TotalPrice.Amount)));
}

