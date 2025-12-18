using AutoServiceFlow.Billing.Domain.ValueObjects.Payments;
using FluentAssertions;

namespace AutoServiceFlow.Billing.Tests.Domain.ValueObjects;

public class ExternalPaymentIdTests
{
    [Fact]
    public void Create_ValidId_ShouldSucceed()
    {
        var id = ExternalPaymentId.Create("mp_12345678");
        id.Value.Should().Be("mp_12345678");
    }

    [Fact]
    public void Create_EmptyId_ShouldThrowException()
    {
        var act = () => ExternalPaymentId.Create("");
        act.Should().Throw<ArgumentException>().WithMessage("*vazio*");
    }

    [Fact]
    public void Create_TooLongId_ShouldThrowException()
    {
        var longId = new string('a', 101);
        var act = () => ExternalPaymentId.Create(longId);
        act.Should().Throw<ArgumentException>().WithMessage("*100 caracteres*");
    }
}

