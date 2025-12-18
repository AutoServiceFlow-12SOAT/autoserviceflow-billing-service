using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.DTOs.BudgetDTOs;

namespace AutoServiceFlow.Billing.Application.UseCases.Budgets.Queries.GetByCode;

public sealed record GetBudgetByCodeQuery(string Code) : IQuery<BudgetResponseDTO>;

