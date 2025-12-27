using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.Dtos.BudgetDtos;

namespace AutoServiceFlow.Billing.Application.UseCases.Budgets.Queries.GetByOrderId;

public sealed record GetBudgetByOrderIdQuery(Guid OrderId) : IQuery<BudgetResponseDto>;

