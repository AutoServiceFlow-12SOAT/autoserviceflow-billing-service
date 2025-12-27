using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.Dtos.BudgetDtos;

namespace AutoServiceFlow.Billing.Application.UseCases.Budgets.Queries.GetById;

public sealed record GetBudgetByIdQuery(Guid Id) : IQuery<BudgetResponseDto>;

