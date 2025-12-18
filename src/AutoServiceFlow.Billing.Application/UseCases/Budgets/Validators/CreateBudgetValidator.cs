using AutoServiceFlow.Billing.Application.UseCases.Budgets.Commands.Create;
using FluentValidation;

namespace AutoServiceFlow.Billing.Application.UseCases.Budgets.Validators;

public sealed class CreateBudgetValidator : AbstractValidator<CreateBudgetCommand>
{
    public CreateBudgetValidator()
    {
        RuleFor(x => x.Request.OrderId)
            .NotEmpty().WithMessage("ID da ordem é obrigatório.");

        RuleFor(x => x.Request.OrderCode)
            .NotEmpty().WithMessage("Código da ordem é obrigatório.")
            .MaximumLength(50).WithMessage("Código da ordem não pode exceder 50 caracteres.");

        RuleFor(x => x.Request.ClientId)
            .NotEmpty().WithMessage("ID do cliente é obrigatório.");

        RuleFor(x => x.Request.ClientName)
            .NotEmpty().WithMessage("Nome do cliente é obrigatório.")
            .MaximumLength(200).WithMessage("Nome do cliente não pode exceder 200 caracteres.");

        RuleFor(x => x.Request.ClientEmail)
            .NotEmpty().WithMessage("Email do cliente é obrigatório.")
            .EmailAddress().WithMessage("Email do cliente inválido.");

        RuleFor(x => x.Request.VehicleId)
            .NotEmpty().WithMessage("ID do veículo é obrigatório.");

        RuleFor(x => x.Request.VehicleDescription)
            .NotEmpty().WithMessage("Descrição do veículo é obrigatória.")
            .MaximumLength(200).WithMessage("Descrição do veículo não pode exceder 200 caracteres.");
    }
}

