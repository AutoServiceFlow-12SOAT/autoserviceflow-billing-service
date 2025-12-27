using AutoServiceFlow.Billing.Application.Contracts.Dtos.PaymentDtos;
using AutoServiceFlow.Billing.Application.UseCases.Payments.Commands.Create;
using AutoServiceFlow.Billing.Application.UseCases.Payments.Validators;
using FluentValidation.TestHelper;

namespace AutoServiceFlow.Billing.Tests.Application.Validators;

public class CreatePaymentValidatorTests
{
    private readonly CreatePaymentValidator _validator = new();

    [Fact]
    public void Validate_WithValidData_ShouldNotHaveErrors()
    {
        var request = new PaymentRequestDto(Guid.NewGuid(), "CreditCard");
        var command = new CreatePaymentCommand(request);

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WithEmptyBudgetId_ShouldHaveError()
    {
        var request = new PaymentRequestDto(Guid.Empty, "CreditCard");
        var command = new CreatePaymentCommand(request);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.BudgetId)
            .WithErrorMessage("ID do orçamento é obrigatório.");
    }

    [Fact]
    public void Validate_WithEmptyPaymentMethod_ShouldHaveError()
    {
        var request = new PaymentRequestDto(Guid.NewGuid(), "");
        var command = new CreatePaymentCommand(request);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.PaymentMethod)
            .WithErrorMessage("Método de pagamento é obrigatório.");
    }

    [Theory]
    [InlineData("Invalid")]
    [InlineData("Cash")]
    [InlineData("Bitcoin")]
    public void Validate_WithInvalidPaymentMethod_ShouldHaveError(string paymentMethod)
    {
        var request = new PaymentRequestDto(Guid.NewGuid(), paymentMethod);
        var command = new CreatePaymentCommand(request);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.PaymentMethod)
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
        var request = new PaymentRequestDto(Guid.NewGuid(), paymentMethod);
        var command = new CreatePaymentCommand(request);

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.Request.PaymentMethod);
    }
}
