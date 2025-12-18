using AutoServiceFlow.Billing.Domain.Enums;
using FluentAssertions;

namespace AutoServiceFlow.Billing.Tests.Domain.Enums;

public class PaymentMethodTests
{
    [Fact]
    public void PaymentMethod_ShouldHaveExpectedValues()
    {
        Enum.GetValues<PaymentMethod>().Should().HaveCount(4);
        Enum.IsDefined(PaymentMethod.CreditCard).Should().BeTrue();
        Enum.IsDefined(PaymentMethod.DebitCard).Should().BeTrue();
        Enum.IsDefined(PaymentMethod.Pix).Should().BeTrue();
        Enum.IsDefined(PaymentMethod.BankSlip).Should().BeTrue();
    }
}

