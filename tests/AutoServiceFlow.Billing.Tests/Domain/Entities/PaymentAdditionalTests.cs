using AutoServiceFlow.Billing.Domain.Entities.PaymentEntities;
using AutoServiceFlow.Billing.Domain.Enums;
using FluentAssertions;

namespace AutoServiceFlow.Billing.Tests.Domain.Entities;

public class PaymentAdditionalTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreatePayment()
    {
        var payment = CreateValidPayment();

        payment.Should().NotBeNull();
        payment.Id.Should().NotBeEmpty();
        payment.Code.Should().NotBeNull();
        payment.Status.Should().Be(PaymentStatus.Pending);
    }

    [Fact]
    public void Create_WithEmptyBudgetId_ShouldThrowException()
    {
        var act = () => Payment.Create(
            Guid.Empty, "BUD-001",
            Guid.NewGuid(), "ORD-001",
            Guid.NewGuid(), "Client",
            100m, PaymentMethod.CreditCard,
            DateTime.UtcNow
        );

        act.Should().Throw<ArgumentException>()
            .WithMessage("*orçamento*");
    }

    [Fact]
    public void Create_WithEmptyOrderId_ShouldThrowException()
    {
        var act = () => Payment.Create(
            Guid.NewGuid(), "BUD-001",
            Guid.Empty, "ORD-001",
            Guid.NewGuid(), "Client",
            100m, PaymentMethod.CreditCard,
            DateTime.UtcNow
        );

        act.Should().Throw<ArgumentException>()
            .WithMessage("*ordem*");
    }

    [Fact]
    public void Create_WithZeroAmount_ShouldThrowException()
    {
        var act = () => Payment.Create(
            Guid.NewGuid(), "BUD-001",
            Guid.NewGuid(), "ORD-001",
            Guid.NewGuid(), "Client",
            0m, PaymentMethod.CreditCard,
            DateTime.UtcNow
        );

        act.Should().Throw<ArgumentException>()
            .WithMessage("*maior que zero*");
    }

    [Fact]
    public void Create_WithNegativeAmount_ShouldThrowException()
    {
        var act = () => Payment.Create(
            Guid.NewGuid(), "BUD-001",
            Guid.NewGuid(), "ORD-001",
            Guid.NewGuid(), "Client",
            -50m, PaymentMethod.CreditCard,
            DateTime.UtcNow
        );

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void SetExternalPaymentInfo_ShouldUpdatePayment()
    {
        var payment = CreateValidPayment();

        payment.SetExternalPaymentInfo("ext-123", "https://payment.url");

        payment.ExternalId.Should().NotBeNull();
        payment.ExternalId!.Value.Should().Be("ext-123");
        payment.ExternalUrl.Should().Be("https://payment.url");
        payment.Status.Should().Be(PaymentStatus.Processing);
        payment.ProcessedAt.Should().NotBeNull();
    }

    [Fact]
    public void MarkAsApproved_FromPending_ShouldSucceed()
    {
        var payment = CreateValidPayment();
        var completedAt = DateTime.UtcNow;

        payment.MarkAsApproved(completedAt);

        payment.Status.Should().Be(PaymentStatus.Approved);
        payment.CompletedAt.Should().Be(completedAt);
    }

    [Fact]
    public void MarkAsApproved_FromProcessing_ShouldSucceed()
    {
        var payment = CreateValidPayment();
        payment.SetExternalPaymentInfo("ext-123", null);
        var completedAt = DateTime.UtcNow;

        payment.MarkAsApproved(completedAt);

        payment.Status.Should().Be(PaymentStatus.Approved);
    }

    [Fact]
    public void MarkAsApproved_FromApproved_ShouldThrowException()
    {
        var payment = CreateValidPayment();
        payment.MarkAsApproved(DateTime.UtcNow);

        var act = () => payment.MarkAsApproved(DateTime.UtcNow);

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void MarkAsRejected_FromPending_ShouldSucceed()
    {
        var payment = CreateValidPayment();

        payment.MarkAsRejected("Card declined");

        payment.Status.Should().Be(PaymentStatus.Rejected);
        payment.FailureReason.Should().Be("Card declined");
        payment.CompletedAt.Should().NotBeNull();
    }

    [Fact]
    public void MarkAsRejected_FromApproved_ShouldThrowException()
    {
        var payment = CreateValidPayment();
        payment.MarkAsApproved(DateTime.UtcNow);

        var act = () => payment.MarkAsRejected("Reason");

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Refund_FromApproved_ShouldSucceed()
    {
        var payment = CreateValidPayment();
        payment.MarkAsApproved(DateTime.UtcNow);

        payment.Refund();

        payment.Status.Should().Be(PaymentStatus.Refunded);
    }

    [Fact]
    public void Refund_FromPending_ShouldThrowException()
    {
        var payment = CreateValidPayment();

        var act = () => payment.Refund();

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*aprovados*");
    }

    [Fact]
    public void Cancel_FromPending_ShouldSucceed()
    {
        var payment = CreateValidPayment();

        payment.Cancel();

        payment.Status.Should().Be(PaymentStatus.Cancelled);
    }

    [Fact]
    public void Cancel_FromApproved_ShouldThrowException()
    {
        var payment = CreateValidPayment();
        payment.MarkAsApproved(DateTime.UtcNow);

        var act = () => payment.Cancel();

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Cancel_FromRefunded_ShouldThrowException()
    {
        var payment = CreateValidPayment();
        payment.MarkAsApproved(DateTime.UtcNow);
        payment.Refund();

        var act = () => payment.Cancel();

        act.Should().Throw<InvalidOperationException>();
    }

    private static Payment CreateValidPayment()
    {
        return Payment.Create(
            Guid.NewGuid(), "BUD-001",
            Guid.NewGuid(), "ORD-001",
            Guid.NewGuid(), "Client",
            100m, PaymentMethod.CreditCard,
            DateTime.UtcNow
        );
    }
}

