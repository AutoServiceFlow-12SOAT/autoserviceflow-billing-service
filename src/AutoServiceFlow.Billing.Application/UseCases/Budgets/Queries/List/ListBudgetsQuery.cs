using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.DTOs.BudgetDTOs;

namespace AutoServiceFlow.Billing.Application.UseCases.Budgets.Queries.List;

public sealed record ListBudgetsQuery(int Page = 1, int PageSize = 10) : IQuery<BudgetListResponseDTO>;

