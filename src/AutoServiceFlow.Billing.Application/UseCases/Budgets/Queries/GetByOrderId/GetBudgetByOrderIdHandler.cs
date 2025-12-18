using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.DTOs.BudgetDTOs;
using AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;
using AutoServiceFlow.Billing.Domain.Interfaces.BudgetInterfaces;
using MediatR;

namespace AutoServiceFlow.Billing.Application.UseCases.Budgets.Queries.GetByOrderId;

public sealed class GetBudgetByOrderIdHandler : IRequestHandler<GetBudgetByOrderIdQuery, BudgetResponseDTO>
{
    private readonly IBudgetRepository _budgetRepository;

    public GetBudgetByOrderIdHandler(IBudgetRepository budgetRepository)
    {
        _budgetRepository = budgetRepository;
    }

    public async Task<BudgetResponseDTO> Handle(GetBudgetByOrderIdQuery query, CancellationToken ct)
    {
        var budget = await _budgetRepository.GetByOrderIdAsync(query.OrderId, ct)
            ?? throw new KeyNotFoundException("Orçamento não encontrado para esta ordem.");

        return MapToResponse(budget);
    }

    private static BudgetResponseDTO MapToResponse(Budget budget) => new(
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
        budget.Items.Select(i => new BudgetItemDTO(
            i.Id,
            i.Type,
            i.Name,
            i.Description,
            i.Quantity,
            i.UnitPrice.Amount,
            i.TotalPrice.Amount)));
}

