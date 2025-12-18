using AutoServiceFlow.Billing.Application.UseCases.Budgets.Commands.Reject;
using AutoServiceFlow.Billing.Application.UseCases.Budgets.Validators;
using FluentValidation.TestHelper;

namespace AutoServiceFlow.Billing.Tests.Application.Validators;

public class RejectBudgetValidatorTests
{
    private readonly RejectBudgetValidator _validator = new();

    [Fact]
    public void Validate_WithValidData_ShouldNotHaveErrors()
    {
        var command = new RejectBudgetCommand(Guid.NewGuid(), "Price too high");

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WithEmptyBudgetId_ShouldHaveError()
    {
        var command = new RejectBudgetCommand(Guid.Empty, "Price too high");

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.BudgetId)
            .WithErrorMessage("ID do orçamento é obrigatório.");
    }

    [Fact]
    public void Validate_WithNullReason_ShouldNotHaveError()
    {
        var command = new RejectBudgetCommand(Guid.NewGuid(), null!);

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.Reason);
    }

    [Fact]
    public void Validate_WithEmptyReason_ShouldNotHaveError()
    {
        var command = new RejectBudgetCommand(Guid.NewGuid(), "");

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.Reason);
    }

    [Fact]
    public void Validate_WithReasonTooLong_ShouldHaveError()
    {
        var command = new RejectBudgetCommand(Guid.NewGuid(), new string('A', 501));

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Reason)
            .WithErrorMessage("Motivo da rejeição não pode exceder 500 caracteres.");
    }

    [Fact]
    public void Validate_WithReasonAtMaxLength_ShouldNotHaveError()
    {
        var command = new RejectBudgetCommand(Guid.NewGuid(), new string('A', 500));

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.Reason);
    }
}

