using AutoServiceFlow.Billing.Domain.ValueObjects.Common;
using FluentAssertions;

namespace AutoServiceFlow.Billing.Tests.Domain.ValueObjects;

public class MoneyAdditionalTests
{
    [Fact]
    public void From_ShouldCreateMoneyWithAmount()
    {
        var money = Money.From(100.50m);

        money.Amount.Should().Be(100.50m);
    }

    [Fact]
    public void FromPositive_WithPositiveAmount_ShouldSucceed()
    {
        var money = Money.FromPositive(50m);

        money.Amount.Should().Be(50m);
    }

    [Fact]
    public void FromPositive_WithZero_ShouldSucceed()
    {
        var money = Money.FromPositive(0m);

        money.Amount.Should().Be(0m);
    }

    [Fact]
    public void FromPositive_WithNegativeAmount_ShouldThrowException()
    {
        var act = () => Money.FromPositive(-10m);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*negativo*");
    }

    [Fact]
    public void Zero_ShouldReturnZeroAmount()
    {
        Money.Zero.Amount.Should().Be(0m);
    }

    [Fact]
    public void Add_ShouldReturnSum()
    {
        var money1 = Money.From(100m);
        var money2 = Money.From(50m);

        var result = money1.Add(money2);

        result.Amount.Should().Be(150m);
    }

    [Fact]
    public void Subtract_ShouldReturnDifference()
    {
        var money1 = Money.From(100m);
        var money2 = Money.From(30m);

        var result = money1.Subtract(money2);

        result.Amount.Should().Be(70m);
    }

    [Fact]
    public void Multiply_ShouldReturnProduct()
    {
        var money = Money.From(25m);

        var result = money.Multiply(4);

        result.Amount.Should().Be(100m);
    }

    [Fact]
    public void ImplicitConversion_ShouldReturnAmount()
    {
        var money = Money.From(99.99m);
        decimal amount = money;

        amount.Should().Be(99.99m);
    }

    [Fact]
    public void ToString_ShouldReturnFormattedCurrency()
    {
        var money = Money.From(1234.56m);

        money.ToString().Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void TwoMoneys_WithSameAmount_ShouldBeEqual()
    {
        var money1 = Money.From(100m);
        var money2 = Money.From(100m);

        money1.Should().Be(money2);
    }

    [Fact]
    public void TwoMoneys_WithDifferentAmounts_ShouldNotBeEqual()
    {
        var money1 = Money.From(100m);
        var money2 = Money.From(200m);

        money1.Should().NotBe(money2);
    }
}

