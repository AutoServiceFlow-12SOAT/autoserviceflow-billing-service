using AutoServiceFlow.Billing.Domain.ValueObjects.Common;
using FluentAssertions;

namespace AutoServiceFlow.Billing.Tests.Domain.Common;

public class ValueObjectTests
{
    [Fact]
    public void Equals_SameValues_ShouldBeEqual()
    {
        var money1 = Money.From(100);
        var money2 = Money.From(100);

        money1.Equals(money2).Should().BeTrue();
        (money1 == money2).Should().BeTrue();
    }

    [Fact]
    public void Equals_DifferentValues_ShouldNotBeEqual()
    {
        var money1 = Money.From(100);
        var money2 = Money.From(200);

        money1.Equals(money2).Should().BeFalse();
        (money1 != money2).Should().BeTrue();
    }

    [Fact]
    public void Equals_Null_ShouldNotBeEqual()
    {
        var money = Money.From(100);

        money.Equals(null).Should().BeFalse();
    }

    [Fact]
    public void GetHashCode_SameValues_ShouldBeSame()
    {
        var money1 = Money.From(100);
        var money2 = Money.From(100);

        money1.GetHashCode().Should().Be(money2.GetHashCode());
    }

    [Fact]
    public void GetHashCode_DifferentValues_ShouldBeDifferent()
    {
        var money1 = Money.From(100);
        var money2 = Money.From(200);

        money1.GetHashCode().Should().NotBe(money2.GetHashCode());
    }
}

