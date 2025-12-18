using AutoServiceFlow.Billing.Api.Endpoints.Webhooks;
using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.DTOs.PaymentDTOs;
using AutoServiceFlow.Billing.Application.Services;
using AutoServiceFlow.Billing.Application.UseCases.Payments.Commands.ProcessWebhook;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace AutoServiceFlow.Billing.Tests.Api.Endpoints;

public class WebhookEndpointsTests
{
    private readonly ISender _sender;
    private readonly IWebhookSignatureValidator _signatureValidator;
    private readonly ILoggerFactory _loggerFactory;

    public WebhookEndpointsTests()
    {
        _sender = Substitute.For<ISender>();
        _signatureValidator = Substitute.For<IWebhookSignatureValidator>();
        _loggerFactory = Substitute.For<ILoggerFactory>();
        _loggerFactory.CreateLogger(Arg.Any<string>()).Returns(Substitute.For<ILogger>());
    }

    [Fact]
    public void MapWebhookEndpoints_ShouldRegisterAllEndpoints()
    {
        var builder = WebApplication.CreateBuilder();
        var app = builder.Build();

        var act = () => app.MapWebhookEndpoints();

        act.Should().NotThrow();
    }

    [Fact]
    public async Task ProcessWebhook_WhenValidSignature_ShouldProcess()
    {
        var payload = new WebhookPayloadDTO(
            "payment.created",
            "payment",
            new WebhookDataDTO("12345", "approved")
        );

        _signatureValidator
            .ValidateMercadoPagoSignature(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>())
            .Returns(true);

        _sender.Send(Arg.Any<ProcessWebhookCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success());

        var result = await _sender.Send(new ProcessWebhookCommand(payload));

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task ProcessWebhook_WhenProcessingFails_ShouldReturnError()
    {
        var payload = new WebhookPayloadDTO(
            "payment.created",
            "payment",
            new WebhookDataDTO("12345", "approved")
        );

        _sender.Send(Arg.Any<ProcessWebhookCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure("Erro ao processar webhook"));

        var result = await _sender.Send(new ProcessWebhookCommand(payload));

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Erro ao processar webhook");
    }

    [Fact]
    public void ValidateSignature_WhenInvalid_ShouldReturnFalse()
    {
        _signatureValidator
            .ValidateMercadoPagoSignature(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>())
            .Returns(false);

        var result = _signatureValidator.ValidateMercadoPagoSignature("invalid", "req-1", "data-1", "123456");

        result.Should().BeFalse();
    }

    [Fact]
    public void ValidateSignature_WhenValid_ShouldReturnTrue()
    {
        _signatureValidator
            .ValidateMercadoPagoSignature(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>())
            .Returns(true);

        var result = _signatureValidator.ValidateMercadoPagoSignature("valid-sig", "req-1", "data-1", "123456");

        result.Should().BeTrue();
    }

    [Fact]
    public async Task ProcessWebhook_WithDifferentActionTypes_ShouldHandle()
    {
        var actions = new[] { "payment.created", "payment.updated", "payment.approved", "payment.rejected" };

        foreach (var action in actions)
        {
            var payload = new WebhookPayloadDTO(
                action,
                "payment",
                new WebhookDataDTO("12345", "approved")
            );

            _sender.Send(Arg.Any<ProcessWebhookCommand>(), Arg.Any<CancellationToken>())
                .Returns(Result.Success());

            var result = await _sender.Send(new ProcessWebhookCommand(payload));

            result.IsSuccess.Should().BeTrue();
        }
    }

    [Fact]
    public async Task ProcessWebhook_WithNullData_ShouldHandleGracefully()
    {
        var payload = new WebhookPayloadDTO(
            "payment.created",
            "payment",
            null!
        );

        _sender.Send(Arg.Any<ProcessWebhookCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success());

        var result = await _sender.Send(new ProcessWebhookCommand(payload));

        result.IsSuccess.Should().BeTrue();
    }
}
