using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.Dtos.BudgetDtos;
using AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;
using AutoServiceFlow.Billing.Domain.Interfaces.BudgetInterfaces;
using MediatR;

namespace AutoServiceFlow.Billing.Application.UseCases.Budgets.Queries.GetById;

public sealed class GetBudgetByIdHandler : IRequestHandler<GetBudgetByIdQuery, BudgetResponseDto>
{
    private readonly IBudgetRepository _budgetRepository;

    public GetBudgetByIdHandler(IBudgetRepository budgetRepository)
    {
        _budgetRepository = budgetRepository;
    }

    public async Task<BudgetResponseDto> Handle(GetBudgetByIdQuery query, CancellationToken ct)
    {
        var budget = await _budgetRepository.GetByIdAsync(query.Id, ct)
            ?? throw new KeyNotFoundException("Orçamento não encontrado.");

        return BudgetMapper.ToResponse(budget);
    }
}

