using AutoServiceFlow.Billing.Application.Common;

namespace AutoServiceFlow.Billing.Application.UseCases.Budgets.Commands.Reject;

public sealed record RejectBudgetCommand(Guid BudgetId, string Reason) : ICommand;

