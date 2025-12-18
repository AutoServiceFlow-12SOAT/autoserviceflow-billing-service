using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.DTOs.BudgetDTOs;

namespace AutoServiceFlow.Billing.Application.UseCases.Budgets.Queries.GetByOrderId;

public sealed record GetBudgetByOrderIdQuery(Guid OrderId) : IQuery<BudgetResponseDTO>;

