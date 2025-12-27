using AutoServiceFlow.Billing.Application.Contracts.Dtos.PaymentDtos;
using AutoServiceFlow.Billing.Application.UseCases.Payments.Commands.ProcessWebhook;
using AutoServiceFlow.Billing.Application.UseCases.Payments.Validators;
using FluentAssertions;
using FluentValidation.TestHelper;

namespace AutoServiceFlow.Billing.Tests.Application.Validators;

public class ProcessWebhookValidatorTests
{
    private readonly ProcessWebhookValidator _validator = new();

    [Fact]
    public void Validate_WithValidData_ShouldNotHaveErrors()
    {
        var data = new WebhookDataDto("payment-123", "approved");
        var payload = new WebhookPayloadDto("payment.updated", "payment", data);
        var command = new ProcessWebhookCommand(payload);

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WithNullPayload_ShouldThrowException()
    {
        var command = new ProcessWebhookCommand(null!);

        var act = () => _validator.TestValidate(command);

        act.Should().Throw<NullReferenceException>();
    }

    [Fact]
    public void Validate_WithEmptyAction_ShouldHaveError()
    {
        var data = new WebhookDataDto("payment-123", "approved");
        var payload = new WebhookPayloadDto("", "payment", data);
        var command = new ProcessWebhookCommand(payload);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Payload.Action)
            .WithErrorMessage("Action é obrigatória.");
    }

    [Fact]
    public void Validate_WithEmptyType_ShouldHaveError()
    {
        var data = new WebhookDataDto("payment-123", "approved");
        var payload = new WebhookPayloadDto("payment.updated", "", data);
        var command = new ProcessWebhookCommand(payload);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Payload.Type)
            .WithErrorMessage("Type é obrigatório.");
    }

    [Fact]
    public void Validate_WithNullData_ShouldHaveError()
    {
        var payload = new WebhookPayloadDto("payment.updated", "payment", null!);
        var command = new ProcessWebhookCommand(payload);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Payload.Data)
            .WithErrorMessage("Data é obrigatória.");
    }

    [Fact]
    public void Validate_WithEmptyDataId_ShouldHaveError()
    {
        var data = new WebhookDataDto("", "approved");
        var payload = new WebhookPayloadDto("payment.updated", "payment", data);
        var command = new ProcessWebhookCommand(payload);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Payload.Data.Id)
            .WithErrorMessage("ID do pagamento é obrigatório.");
    }

    [Fact]
    public void Validate_WithNullStatus_ShouldNotHaveError()
    {
        var data = new WebhookDataDto("payment-123", null);
        var payload = new WebhookPayloadDto("payment.updated", "payment", data);
        var command = new ProcessWebhookCommand(payload);

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.Payload.Data.Status);
    }
}

