using AutoServiceFlow.Billing.Application.Contracts.DTOs.PaymentDTOs;
using AutoServiceFlow.Billing.Application.UseCases.Payments.Commands.ProcessWebhook;
using AutoServiceFlow.Billing.Domain.Entities.PaymentEntities;
using AutoServiceFlow.Billing.Domain.Enums;
using AutoServiceFlow.Billing.Domain.Interfaces;
using AutoServiceFlow.Billing.Domain.Interfaces.PaymentInterfaces;
using FluentAssertions;
using MassTransit;
using NSubstitute;

namespace AutoServiceFlow.Billing.Tests.Application.UseCases.Payments;

public class ProcessWebhookHandlerTests
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ProcessWebhookHandler _handler;

    public ProcessWebhookHandlerTests()
    {
        _paymentRepository = Substitute.For<IPaymentRepository>();
        _unitOfWork = Substitute.For<IUnitOfWork>();
        _publishEndpoint = Substitute.For<IPublishEndpoint>();
        _unitOfWork.ExecuteAsync(Arg.Any<Func<CancellationToken, Task>>(), Arg.Any<CancellationToken>())
            .Returns(callInfo =>
            {
                var func = callInfo.Arg<Func<CancellationToken, Task>>();
                return func(CancellationToken.None);
            });
        _handler = new ProcessWebhookHandler(_paymentRepository, _unitOfWork, _publishEndpoint);
    }

    [Fact]
    public async Task Handle_PaymentApproved_ShouldUpdatePayment()
    {
        var payment = Payment.Create(
            Guid.NewGuid(), "ORC-001", Guid.NewGuid(), "OS-001",
            Guid.NewGuid(), "Fernando", 100m, PaymentMethod.Pix, DateTime.UtcNow);
        payment.SetExternalPaymentInfo("external_123", "http://payment.url");

        var payload = new WebhookPayloadDTO(
            "payment.approved",
            "payment",
            new WebhookDataDTO("external_123", "approved"));

        _paymentRepository.GetByExternalIdAsync("external_123", Arg.Any<CancellationToken>())
            .Returns(payment);

        var result = await _handler.Handle(
            new ProcessWebhookCommand(payload),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        await _paymentRepository.Received(1).UpdateAsync(Arg.Any<Payment>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_PaymentRejected_ShouldUpdatePayment()
    {
        var payment = Payment.Create(
            Guid.NewGuid(), "ORC-001", Guid.NewGuid(), "OS-001",
            Guid.NewGuid(), "Fernando", 100m, PaymentMethod.Pix, DateTime.UtcNow);
        payment.SetExternalPaymentInfo("external_456", "http://payment.url");

        var payload = new WebhookPayloadDTO(
            "payment.rejected",
            "payment",
            new WebhookDataDTO("external_456", "rejected"));

        _paymentRepository.GetByExternalIdAsync("external_456", Arg.Any<CancellationToken>())
            .Returns(payment);

        var result = await _handler.Handle(
            new ProcessWebhookCommand(payload),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_PaymentNotFound_ShouldReturnFailure()
    {
        var payload = new WebhookPayloadDTO(
            "payment.approved",
            "payment",
            new WebhookDataDTO("unknown_id", "approved"));

        _paymentRepository.GetByExternalIdAsync("unknown_id", Arg.Any<CancellationToken>())
            .Returns((Payment?)null);

        var result = await _handler.Handle(
            new ProcessWebhookCommand(payload),
            CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("não encontrado");
    }

    [Fact]
    public async Task Handle_NonPaymentType_ShouldReturnSuccess()
    {
        var payload = new WebhookPayloadDTO(
            "subscription.created",
            "subscription",
            new WebhookDataDTO("sub_123", null));

        var result = await _handler.Handle(
            new ProcessWebhookCommand(payload),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
    }
}
