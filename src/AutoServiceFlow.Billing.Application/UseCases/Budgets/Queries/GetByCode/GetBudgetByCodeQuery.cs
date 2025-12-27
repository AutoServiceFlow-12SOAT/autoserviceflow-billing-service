using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.Dtos.BudgetDtos;

namespace AutoServiceFlow.Billing.Application.UseCases.Budgets.Queries.GetByCode;

public sealed record GetBudgetByCodeQuery(string Code) : IQuery<BudgetResponseDto>;

