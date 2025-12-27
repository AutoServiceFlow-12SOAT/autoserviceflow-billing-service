using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.Dtos.BudgetDtos;

namespace AutoServiceFlow.Billing.Application.UseCases.Budgets.Commands.AddItem;

public sealed record AddBudgetItemCommand(Guid BudgetId, AddBudgetItemDto Item) : ICommand<BudgetResponseDto>;

