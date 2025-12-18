using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.DTOs.BudgetDTOs;

namespace AutoServiceFlow.Billing.Application.UseCases.Budgets.Commands.AddItem;

public sealed record AddBudgetItemCommand(Guid BudgetId, AddBudgetItemDTO Item) : ICommand<BudgetResponseDTO>;

