using AutoServiceFlow.Billing.Domain.ValueObjects.Payments;
using FluentAssertions;

namespace AutoServiceFlow.Billing.Tests.Domain.ValueObjects;

public class PaymentCodeTests
{
    [Fact]
    public void Generate_ShouldCreateValidCode()
    {
        var code = PaymentCode.Generate();
        code.Value.Should().StartWith("PAY-");
        code.Value.Should().HaveLength(18);
    }

    [Fact]
    public void Create_ValidCode_ShouldSucceed()
    {
        var code = PaymentCode.Create("PAY-20251214ABC123");
        code.Value.Should().Be("PAY-20251214ABC123");
    }

    [Fact]
    public void Create_EmptyCode_ShouldThrowException()
    {
        var act = () => PaymentCode.Create("");
        act.Should().Throw<ArgumentException>().WithMessage("*vazio*");
    }

    [Fact]
    public void Create_InvalidFormat_ShouldThrowException()
    {
        var act = () => PaymentCode.Create("INVALID");
        act.Should().Throw<ArgumentException>().WithMessage("*inválido*");
    }
}

