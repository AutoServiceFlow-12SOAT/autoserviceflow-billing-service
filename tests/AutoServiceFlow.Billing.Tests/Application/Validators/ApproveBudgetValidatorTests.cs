using AutoServiceFlow.Billing.Application.UseCases.Budgets.Commands.Approve;
using AutoServiceFlow.Billing.Application.UseCases.Budgets.Validators;
using FluentValidation.TestHelper;

namespace AutoServiceFlow.Billing.Tests.Application.Validators;

public class ApproveBudgetValidatorTests
{
    private readonly ApproveBudgetValidator _validator = new();

    [Fact]
    public void Validate_WithValidData_ShouldNotHaveErrors()
    {
        var command = new ApproveBudgetCommand(Guid.NewGuid(), "CreditCard");

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WithEmptyBudgetId_ShouldHaveError()
    {
        var command = new ApproveBudgetCommand(Guid.Empty, "CreditCard");

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.BudgetId)
            .WithErrorMessage("ID do orçamento é obrigatório.");
    }

    [Fact]
    public void Validate_WithEmptyPaymentMethod_ShouldHaveError()
    {
        var command = new ApproveBudgetCommand(Guid.NewGuid(), "");

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.PaymentMethod)
            .WithErrorMessage("Método de pagamento é obrigatório.");
    }

    [Theory]
    [InlineData("Invalid")]
    [InlineData("Cash")]
    [InlineData("Bitcoin")]
    public void Validate_WithInvalidPaymentMethod_ShouldHaveError(string paymentMethod)
    {
        var command = new ApproveBudgetCommand(Guid.NewGuid(), paymentMethod);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.PaymentMethod)
            .WithErrorMessage("Método de pagamento inválido. Use: CreditCard, DebitCard, Pix ou BankSlip.");
    }

    [Theory]
    [InlineData("CreditCard")]
    [InlineData("creditcard")]
    [InlineData("DebitCard")]
    [InlineData("debitcard")]
    [InlineData("Pix")]
    [InlineData("pix")]
    [InlineData("BankSlip")]
    [InlineData("bankslip")]
    public void Validate_WithValidPaymentMethod_ShouldNotHaveError(string paymentMethod)
    {
        var command = new ApproveBudgetCommand(Guid.NewGuid(), paymentMethod);

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.PaymentMethod);
    }
}
