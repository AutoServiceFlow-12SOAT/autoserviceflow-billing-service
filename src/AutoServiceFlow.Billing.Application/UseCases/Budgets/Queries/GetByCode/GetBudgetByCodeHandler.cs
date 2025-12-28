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

        return BudgetMapper.ToResponse(budget);
    }
}

