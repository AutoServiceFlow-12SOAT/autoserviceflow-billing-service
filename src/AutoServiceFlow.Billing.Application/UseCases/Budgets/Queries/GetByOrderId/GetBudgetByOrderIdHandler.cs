using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.Dtos.BudgetDtos;
using AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;
using AutoServiceFlow.Billing.Domain.Interfaces.BudgetInterfaces;
using MediatR;

namespace AutoServiceFlow.Billing.Application.UseCases.Budgets.Queries.GetByOrderId;

public sealed class GetBudgetByOrderIdHandler : IRequestHandler<GetBudgetByOrderIdQuery, BudgetResponseDto>
{
    private readonly IBudgetRepository _budgetRepository;

    public GetBudgetByOrderIdHandler(IBudgetRepository budgetRepository)
    {
        _budgetRepository = budgetRepository;
    }

    public async Task<BudgetResponseDto> Handle(GetBudgetByOrderIdQuery query, CancellationToken ct)
    {
        var budget = await _budgetRepository.GetByOrderIdAsync(query.OrderId, ct)
            ?? throw new KeyNotFoundException("Orçamento não encontrado para esta ordem.");

        return BudgetMapper.ToResponse(budget);
    }
}

