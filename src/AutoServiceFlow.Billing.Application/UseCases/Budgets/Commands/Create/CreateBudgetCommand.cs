using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.Dtos.BudgetDtos;

namespace AutoServiceFlow.Billing.Application.UseCases.Budgets.Commands.Create;

public sealed record CreateBudgetCommand(BudgetRequestDto Request) : ICommand<BudgetResponseDto>;

