using AutoServiceFlow.Billing.Domain.Enums;
using FluentAssertions;

namespace AutoServiceFlow.Billing.Tests.Domain.Enums;

public class PaymentStatusTests
{
    [Fact]
    public void PaymentStatus_ShouldHaveExpectedValues()
    {
        Enum.GetValues<PaymentStatus>().Should().HaveCount(6);
        Enum.IsDefined(PaymentStatus.Pending).Should().BeTrue();
        Enum.IsDefined(PaymentStatus.Processing).Should().BeTrue();
        Enum.IsDefined(PaymentStatus.Approved).Should().BeTrue();
        Enum.IsDefined(PaymentStatus.Rejected).Should().BeTrue();
        Enum.IsDefined(PaymentStatus.Refunded).Should().BeTrue();
        Enum.IsDefined(PaymentStatus.Cancelled).Should().BeTrue();
    }
}

