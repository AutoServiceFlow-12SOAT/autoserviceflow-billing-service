using AutoServiceFlow.Billing.Application.UseCases.Budgets.Commands.Approve;
using FluentValidation;

namespace AutoServiceFlow.Billing.Application.UseCases.Budgets.Validators;

public sealed class ApproveBudgetValidator : AbstractValidator<ApproveBudgetCommand>
{
    private static readonly string[] ValidPaymentMethods = ["CreditCard", "DebitCard", "Pix", "BankSlip"];

    public ApproveBudgetValidator()
    {
        RuleFor(x => x.BudgetId)
            .NotEmpty().WithMessage("ID do orçamento é obrigatório.");

        RuleFor(x => x.PaymentMethod)
            .NotEmpty().WithMessage("Método de pagamento é obrigatório.")
            .Must(m => ValidPaymentMethods.Contains(m, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Método de pagamento inválido. Use: CreditCard, DebitCard, Pix ou BankSlip.");
    }
}

