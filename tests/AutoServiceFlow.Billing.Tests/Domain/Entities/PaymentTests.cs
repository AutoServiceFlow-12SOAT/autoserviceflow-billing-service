using AutoServiceFlow.Billing.Domain.Entities.PaymentEntities;
using AutoServiceFlow.Billing.Domain.Enums;
using FluentAssertions;

namespace AutoServiceFlow.Billing.Tests.Domain.Entities;

public class PaymentTests
{
    [Fact]
    public void Create_ValidData_ShouldCreatePayment()
    {
        var payment = Payment.Create(
            Guid.NewGuid(),
            "ORC-001",
            Guid.NewGuid(),
            "OS-001",
            Guid.NewGuid(),
            "João Silva",
            150.00m,
            PaymentMethod.Pix,
            DateTime.UtcNow);

        payment.Should().NotBeNull();
        payment.Status.Should().Be(PaymentStatus.Pending);
        payment.Amount.Amount.Should().Be(150.00m);
    }

    [Fact]
    public void Create_ZeroAmount_ShouldThrowException()
    {
        var act = () => Payment.Create(
            Guid.NewGuid(),
            "ORC-001",
            Guid.NewGuid(),
            "OS-001",
            Guid.NewGuid(),
            "João",
            0,
            PaymentMethod.Pix,
            DateTime.UtcNow);

        act.Should().Throw<ArgumentException>().WithMessage("*maior que zero*");
    }

    [Fact]
    public void SetExternalPaymentInfo_ShouldUpdateStatus()
    {
        var payment = CreateValidPayment();

        payment.SetExternalPaymentInfo("mp_12345", "https://mercadopago.com/pay/12345");

        payment.Status.Should().Be(PaymentStatus.Processing);
        payment.ExternalId!.Value.Should().Be("mp_12345");
        payment.ExternalUrl.Should().Be("https://mercadopago.com/pay/12345");
    }

    [Fact]
    public void MarkAsApproved_ProcessingPayment_ShouldChangeStatus()
    {
        var payment = CreateValidPayment();
        payment.SetExternalPaymentInfo("mp_12345", null);

        payment.MarkAsApproved(DateTime.UtcNow);

        payment.Status.Should().Be(PaymentStatus.Approved);
        payment.CompletedAt.Should().NotBeNull();
    }

    [Fact]
    public void MarkAsApproved_ApprovedPayment_ShouldThrowException()
    {
        var payment = CreateValidPayment();
        payment.MarkAsApproved(DateTime.UtcNow);

        var act = () => payment.MarkAsApproved(DateTime.UtcNow);
        act.Should().Throw<InvalidOperationException>().WithMessage("*pendentes ou em processamento*");
    }

    [Fact]
    public void MarkAsRejected_ProcessingPayment_ShouldChangeStatus()
    {
        var payment = CreateValidPayment();
        payment.SetExternalPaymentInfo("mp_12345", null);

        payment.MarkAsRejected("Cartão recusado");

        payment.Status.Should().Be(PaymentStatus.Rejected);
        payment.FailureReason.Should().Be("Cartão recusado");
    }

    [Fact]
    public void Refund_ApprovedPayment_ShouldChangeStatus()
    {
        var payment = CreateValidPayment();
        payment.MarkAsApproved(DateTime.UtcNow);

        payment.Refund();

        payment.Status.Should().Be(PaymentStatus.Refunded);
    }

    [Fact]
    public void Refund_PendingPayment_ShouldThrowException()
    {
        var payment = CreateValidPayment();

        var act = () => payment.Refund();
        act.Should().Throw<InvalidOperationException>().WithMessage("*aprovados*reembolsados*");
    }

    [Fact]
    public void Cancel_PendingPayment_ShouldChangeStatus()
    {
        var payment = CreateValidPayment();

        payment.Cancel();

        payment.Status.Should().Be(PaymentStatus.Cancelled);
    }

    [Fact]
    public void Cancel_ApprovedPayment_ShouldThrowException()
    {
        var payment = CreateValidPayment();
        payment.MarkAsApproved(DateTime.UtcNow);

        var act = () => payment.Cancel();
        act.Should().Throw<InvalidOperationException>().WithMessage("*aprovados ou reembolsados*cancelados*");
    }

    private static Payment CreateValidPayment() => Payment.Create(
        Guid.NewGuid(),
        "ORC-001",
        Guid.NewGuid(),
        "OS-001",
        Guid.NewGuid(),
        "João Silva",
        150.00m,
        PaymentMethod.Pix,
        DateTime.UtcNow);
}

