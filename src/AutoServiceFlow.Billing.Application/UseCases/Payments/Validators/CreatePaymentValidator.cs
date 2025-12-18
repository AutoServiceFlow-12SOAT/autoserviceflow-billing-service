using AutoServiceFlow.Billing.Application.UseCases.Payments.Commands.Create;
using FluentValidation;

namespace AutoServiceFlow.Billing.Application.UseCases.Payments.Validators;

public sealed class CreatePaymentValidator : AbstractValidator<CreatePaymentCommand>
{
    private static readonly string[] ValidPaymentMethods = ["CreditCard", "DebitCard", "Pix", "BankSlip"];

    public CreatePaymentValidator()
    {
        RuleFor(x => x.Request.BudgetId)
            .NotEmpty().WithMessage("ID do orçamento é obrigatório.");

        RuleFor(x => x.Request.PaymentMethod)
            .NotEmpty().WithMessage("Método de pagamento é obrigatório.")
            .Must(m => ValidPaymentMethods.Contains(m, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Método de pagamento inválido. Use: CreditCard, DebitCard, Pix ou BankSlip.");
    }
}

