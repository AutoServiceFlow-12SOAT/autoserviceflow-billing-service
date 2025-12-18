using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.DTOs.BudgetDTOs;

namespace AutoServiceFlow.Billing.Application.UseCases.Budgets.Queries.GetById;

public sealed record GetBudgetByIdQuery(Guid Id) : IQuery<BudgetResponseDTO>;

