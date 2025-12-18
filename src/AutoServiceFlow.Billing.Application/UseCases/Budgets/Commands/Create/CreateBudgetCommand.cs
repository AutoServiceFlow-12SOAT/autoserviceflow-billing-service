using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.DTOs.BudgetDTOs;

namespace AutoServiceFlow.Billing.Application.UseCases.Budgets.Commands.Create;

public sealed record CreateBudgetCommand(BudgetRequestDTO Request) : ICommand<BudgetResponseDTO>;

