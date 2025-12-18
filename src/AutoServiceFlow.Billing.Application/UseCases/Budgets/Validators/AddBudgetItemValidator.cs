using AutoServiceFlow.Billing.Application.UseCases.Budgets.Commands.AddItem;
using FluentValidation;

namespace AutoServiceFlow.Billing.Application.UseCases.Budgets.Validators;

public sealed class AddBudgetItemValidator : AbstractValidator<AddBudgetItemCommand>
{
    public AddBudgetItemValidator()
    {
        RuleFor(x => x.BudgetId)
            .NotEmpty().WithMessage("ID do orçamento é obrigatório.");

        RuleFor(x => x.Item.Type)
            .NotEmpty().WithMessage("Tipo do item é obrigatório.")
            .Must(t => t.Equals("Service", StringComparison.OrdinalIgnoreCase) || 
                       t.Equals("Part", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Tipo do item deve ser 'Service' ou 'Part'.");

        RuleFor(x => x.Item.Name)
            .NotEmpty().WithMessage("Nome do item é obrigatório.")
            .MaximumLength(200).WithMessage("Nome do item não pode exceder 200 caracteres.");

        RuleFor(x => x.Item.Quantity)
            .GreaterThan(0).WithMessage("Quantidade deve ser maior que zero.");

        RuleFor(x => x.Item.UnitPrice)
            .GreaterThanOrEqualTo(0).WithMessage("Preço unitário não pode ser negativo.");
    }
}

