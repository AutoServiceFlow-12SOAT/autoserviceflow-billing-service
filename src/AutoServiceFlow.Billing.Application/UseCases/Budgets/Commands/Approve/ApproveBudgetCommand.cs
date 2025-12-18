using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.DTOs.PaymentDTOs;

namespace AutoServiceFlow.Billing.Application.UseCases.Budgets.Commands.Approve;

public sealed record ApproveBudgetCommand(Guid BudgetId, string PaymentMethod) : ICommand<PaymentResponseDTO>;

