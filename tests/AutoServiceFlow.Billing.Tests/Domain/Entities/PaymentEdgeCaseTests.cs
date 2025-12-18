using AutoServiceFlow.Billing.Domain.Entities.PaymentEntities;
using AutoServiceFlow.Billing.Domain.Enums;
using FluentAssertions;

namespace AutoServiceFlow.Billing.Tests.Domain.Entities;

public class PaymentEdgeCaseTests
{
    [Fact]
    public void Create_EmptyBudgetId_ShouldThrowException()
    {
        var act = () => Payment.Create(
            Guid.Empty, "ORC-001", Guid.NewGuid(), "OS-001",
            Guid.NewGuid(), "João", 100, PaymentMethod.Pix, DateTime.UtcNow);

        act.Should().Throw<ArgumentException>().WithMessage("*orçamento*vazio*");
    }

    [Fact]
    public void Create_EmptyOrderId_ShouldThrowException()
    {
        var act = () => Payment.Create(
            Guid.NewGuid(), "ORC-001", Guid.Empty, "OS-001",
            Guid.NewGuid(), "João", 100, PaymentMethod.Pix, DateTime.UtcNow);

        act.Should().Throw<ArgumentException>().WithMessage("*ordem*vazio*");
    }

    [Fact]
    public void Create_NegativeAmount_ShouldThrowException()
    {
        var act = () => Payment.Create(
            Guid.NewGuid(), "ORC-001", Guid.NewGuid(), "OS-001",
            Guid.NewGuid(), "João", -50, PaymentMethod.Pix, DateTime.UtcNow);

        act.Should().Throw<ArgumentException>().WithMessage("*maior que zero*");
    }

    [Theory]
    [InlineData(PaymentMethod.CreditCard)]
    [InlineData(PaymentMethod.DebitCard)]
    [InlineData(PaymentMethod.Pix)]
    [InlineData(PaymentMethod.BankSlip)]
    public void Create_AllPaymentMethods_ShouldSucceed(PaymentMethod method)
    {
        var payment = Payment.Create(
            Guid.NewGuid(), "ORC-001", Guid.NewGuid(), "OS-001",
            Guid.NewGuid(), "João", 100, method, DateTime.UtcNow);

        payment.Method.Should().Be(method);
    }

    [Fact]
    public void SetExternalPaymentInfo_ShouldSetProcessedAt()
    {
        var payment = CreateValidPayment();
        payment.SetExternalPaymentInfo("ext_123", "https://pay.com/123");
        
        payment.ProcessedAt.Should().NotBeNull();
        payment.ExternalUrl.Should().Be("https://pay.com/123");
    }

    [Fact]
    public void MarkAsRejected_ShouldSetCompletedAt()
    {
        var payment = CreateValidPayment();
        payment.MarkAsRejected("Insufficient funds");

        payment.Status.Should().Be(PaymentStatus.Rejected);
        payment.CompletedAt.Should().NotBeNull();
    }

    [Fact]
    public void Cancel_ProcessingPayment_ShouldSucceed()
    {
        var payment = CreateValidPayment();
        payment.SetExternalPaymentInfo("ext_123", null);
        payment.Cancel();

        payment.Status.Should().Be(PaymentStatus.Cancelled);
    }

    [Fact]
    public void Refund_RefundedPayment_ShouldThrowException()
    {
        var payment = CreateValidPayment();
        payment.MarkAsApproved(DateTime.UtcNow);
        payment.Refund();

        var act = () => payment.Refund();
        act.Should().Throw<InvalidOperationException>();
    }

    private static Payment CreateValidPayment() => Payment.Create(
        Guid.NewGuid(), "ORC-001", Guid.NewGuid(), "OS-001",
        Guid.NewGuid(), "João", 100, PaymentMethod.Pix, DateTime.UtcNow);
}

