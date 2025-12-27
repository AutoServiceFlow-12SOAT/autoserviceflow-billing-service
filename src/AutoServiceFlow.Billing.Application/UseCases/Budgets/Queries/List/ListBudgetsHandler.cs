using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.Dtos.BudgetDtos;
using AutoServiceFlow.Billing.Domain.Interfaces.BudgetInterfaces;
using MediatR;

namespace AutoServiceFlow.Billing.Application.UseCases.Budgets.Queries.List;

public sealed class ListBudgetsHandler : IRequestHandler<ListBudgetsQuery, BudgetListResponseDto>
{
    private readonly IBudgetRepository _budgetRepository;

    public ListBudgetsHandler(IBudgetRepository budgetRepository)
    {
        _budgetRepository = budgetRepository;
    }

    public async Task<BudgetListResponseDto> Handle(ListBudgetsQuery query, CancellationToken ct)
    {
        var items = await _budgetRepository.GetAllAsync(query.Page, query.PageSize, ct);
        var totalCount = await _budgetRepository.CountAsync(ct);
        var totalPages = (int)Math.Ceiling((double)totalCount / query.PageSize);

        return new BudgetListResponseDto(
            items.Select(b => new BudgetListItemDto(
                b.Id,
                b.Code,
                b.OrderCode,
                b.ClientName,
                b.VehicleDescription,
                b.Status.ToString(),
                b.TotalAmount,
                b.CreatedAt,
                b.ExpiresAt)),
            query.Page,
            query.PageSize,
            totalCount,
            totalPages);
    }
}

