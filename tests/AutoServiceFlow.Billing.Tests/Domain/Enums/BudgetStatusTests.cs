using AutoServiceFlow.Billing.Domain.Enums;
using FluentAssertions;

namespace AutoServiceFlow.Billing.Tests.Domain.Enums;

public class BudgetStatusTests
{
    [Fact]
    public void BudgetStatus_ShouldHaveExpectedValues()
    {
        Enum.GetValues<BudgetStatus>().Should().HaveCount(5);
        Enum.IsDefined(BudgetStatus.Pending).Should().BeTrue();
        Enum.IsDefined(BudgetStatus.Approved).Should().BeTrue();
        Enum.IsDefined(BudgetStatus.Rejected).Should().BeTrue();
        Enum.IsDefined(BudgetStatus.Expired).Should().BeTrue();
        Enum.IsDefined(BudgetStatus.Cancelled).Should().BeTrue();
    }

    [Fact]
    public void BudgetStatus_ToString_ShouldReturnCorrectValue()
    {
        BudgetStatus.Pending.ToString().Should().Be("Pending");
        BudgetStatus.Approved.ToString().Should().Be("Approved");
    }
}

