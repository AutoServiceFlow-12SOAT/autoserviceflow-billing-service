using AutoServiceFlow.Billing.Domain.ValueObjects.Common;
using FluentAssertions;

namespace AutoServiceFlow.Billing.Tests.Domain.ValueObjects;

public class MoneyTests
{
    [Fact]
    public void From_ValidAmount_ShouldCreateMoney()
    {
        var money = Money.From(100.50m);
        money.Amount.Should().Be(100.50m);
    }

    [Fact]
    public void FromPositive_NegativeAmount_ShouldThrowException()
    {
        var act = () => Money.FromPositive(-10);
        act.Should().Throw<ArgumentException>().WithMessage("*negativo*");
    }

    [Fact]
    public void FromPositive_ZeroAmount_ShouldCreateMoney()
    {
        var money = Money.FromPositive(0);
        money.Amount.Should().Be(0);
    }

    [Fact]
    public void Add_TwoMoneyValues_ShouldReturnSum()
    {
        var money1 = Money.From(50);
        var money2 = Money.From(30);
        var result = money1.Add(money2);
        result.Amount.Should().Be(80);
    }

    [Fact]
    public void Subtract_TwoMoneyValues_ShouldReturnDifference()
    {
        var money1 = Money.From(100);
        var money2 = Money.From(30);
        var result = money1.Subtract(money2);
        result.Amount.Should().Be(70);
    }

    [Fact]
    public void Multiply_ByQuantity_ShouldReturnProduct()
    {
        var money = Money.From(25);
        var result = money.Multiply(4);
        result.Amount.Should().Be(100);
    }

    [Fact]
    public void Zero_ShouldReturnZeroAmount()
    {
        Money.Zero.Amount.Should().Be(0);
    }

    [Fact]
    public void ImplicitOperator_ShouldReturnAmount()
    {
        var money = Money.From(150);
        decimal amount = money;
        amount.Should().Be(150);
    }
}

