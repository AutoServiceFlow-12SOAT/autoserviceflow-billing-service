using AutoServiceFlow.Billing.Domain.Constants;
using FluentAssertions;

namespace AutoServiceFlow.Billing.Tests.Domain.Constants;

public class BusinessRulesTests
{
    [Fact]
    public void MaxBudgetAmount_ShouldBe500000()
    {
        BusinessRules.MaxBudgetAmount.Should().Be(500_000m);
    }

    [Fact]
    public void MinBudgetAmount_ShouldBe10()
    {
        BusinessRules.MinBudgetAmount.Should().Be(10m);
    }

    [Fact]
    public void MaxSingleItemAmount_ShouldBe100000()
    {
        BusinessRules.MaxSingleItemAmount.Should().Be(100_000m);
    }

    [Fact]
    public void MaxItemsPerBudget_ShouldBe100()
    {
        BusinessRules.MaxItemsPerBudget.Should().Be(100);
    }

    [Fact]
    public void BudgetExpirationDays_ShouldBe7()
    {
        BusinessRules.BudgetExpirationDays.Should().Be(7);
    }

    [Fact]
    public void MaxPaymentRetries_ShouldBe3()
    {
        BusinessRules.MaxPaymentRetries.Should().Be(3);
    }

    [Fact]
    public void MinPaymentAmount_ShouldBe1()
    {
        BusinessRules.MinPaymentAmount.Should().Be(1m);
    }

    [Fact]
    public void ErrorMessages_BudgetAmountExceeded_ShouldNotBeEmpty()
    {
        BusinessRules.ErrorMessages.BudgetAmountExceeded.Should().NotBeNullOrEmpty();
        BusinessRules.ErrorMessages.BudgetAmountExceeded.Should().Contain("500.000");
    }

    [Fact]
    public void ErrorMessages_BudgetAmountTooLow_ShouldNotBeEmpty()
    {
        BusinessRules.ErrorMessages.BudgetAmountTooLow.Should().NotBeNullOrEmpty();
        BusinessRules.ErrorMessages.BudgetAmountTooLow.Should().Contain("10");
    }

    [Fact]
    public void ErrorMessages_ItemAmountExceeded_ShouldNotBeEmpty()
    {
        BusinessRules.ErrorMessages.ItemAmountExceeded.Should().NotBeNullOrEmpty();
        BusinessRules.ErrorMessages.ItemAmountExceeded.Should().Contain("100.000");
    }

    [Fact]
    public void ErrorMessages_MaxItemsExceeded_ShouldNotBeEmpty()
    {
        BusinessRules.ErrorMessages.MaxItemsExceeded.Should().NotBeNullOrEmpty();
        BusinessRules.ErrorMessages.MaxItemsExceeded.Should().Contain("100");
    }

    [Fact]
    public void ErrorMessages_BudgetExpired_ShouldNotBeEmpty()
    {
        BusinessRules.ErrorMessages.BudgetExpired.Should().NotBeNullOrEmpty();
        BusinessRules.ErrorMessages.BudgetExpired.Should().Contain("expirou");
    }

    [Fact]
    public void ErrorMessages_PaymentAmountTooLow_ShouldNotBeEmpty()
    {
        BusinessRules.ErrorMessages.PaymentAmountTooLow.Should().NotBeNullOrEmpty();
        BusinessRules.ErrorMessages.PaymentAmountTooLow.Should().Contain("1");
    }
}
