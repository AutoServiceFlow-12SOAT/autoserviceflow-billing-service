using AutoServiceFlow.Billing.Application.UseCases.Payments.Commands.ProcessWebhook;
using FluentValidation;

namespace AutoServiceFlow.Billing.Application.UseCases.Payments.Validators;

public sealed class ProcessWebhookValidator : AbstractValidator<ProcessWebhookCommand>
{
    public ProcessWebhookValidator()
    {
        RuleFor(x => x.Payload)
            .NotNull().WithMessage("Payload do webhook é obrigatório.");

        RuleFor(x => x.Payload.Action)
            .NotEmpty().WithMessage("Action é obrigatória.");

        RuleFor(x => x.Payload.Type)
            .NotEmpty().WithMessage("Type é obrigatório.");

        RuleFor(x => x.Payload.Data)
            .NotNull().WithMessage("Data é obrigatória.");

        RuleFor(x => x.Payload.Data.Id)
            .NotEmpty().WithMessage("ID do pagamento é obrigatório.")
            .When(x => x.Payload?.Data is not null);
    }
}

