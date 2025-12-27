using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.Dtos.BudgetDtos;
using AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;
using AutoServiceFlow.Billing.Domain.Interfaces.BudgetInterfaces;
using MediatR;

namespace AutoServiceFlow.Billing.Application.UseCases.Budgets.Queries.GetByCode;

public sealed class GetBudgetByCodeHandler : IRequestHandler<GetBudgetByCodeQuery, BudgetResponseDto>
{
    private readonly IBudgetRepository _budgetRepository;

    public GetBudgetByCodeHandler(IBudgetRepository budgetRepository)
    {
        _budgetRepository = budgetRepository;
    }

    public async Task<BudgetResponseDto> Handle(GetBudgetByCodeQuery query, CancellationToken ct)
    {
        var budget = await _budgetRepository.GetByCodeAsync(query.Code, ct)
            ?? throw new KeyNotFoundException("Orçamento não encontrado.");

        return MapToResponse(budget);
    }

    private static BudgetResponseDto MapToResponse(Budget budget) => new(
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

