using AutoServiceFlow.Billing.Application.UseCases.Budgets.Commands.Reject;
using FluentValidation;

namespace AutoServiceFlow.Billing.Application.UseCases.Budgets.Validators;

public sealed class RejectBudgetValidator : AbstractValidator<RejectBudgetCommand>
{
    public RejectBudgetValidator()
    {
        RuleFor(x => x.BudgetId)
            .NotEmpty().WithMessage("ID do orçamento é obrigatório.");

        RuleFor(x => x.Reason)
            .MaximumLength(500).WithMessage("Motivo da rejeição não pode exceder 500 caracteres.");
    }
}

