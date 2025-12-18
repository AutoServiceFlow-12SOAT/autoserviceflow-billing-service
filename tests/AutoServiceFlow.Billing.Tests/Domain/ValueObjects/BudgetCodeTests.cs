using AutoServiceFlow.Billing.Domain.ValueObjects.Budgets;
using FluentAssertions;

namespace AutoServiceFlow.Billing.Tests.Domain.ValueObjects;

public class BudgetCodeTests
{
    [Fact]
    public void Generate_ShouldCreateValidCode()
    {
        var code = BudgetCode.Generate();
        code.Value.Should().StartWith("ORC-");
        code.Value.Should().HaveLength(18);
    }

    [Fact]
    public void Create_ValidCode_ShouldSucceed()
    {
        var code = BudgetCode.Create("ORC-20251214ABC123");
        code.Value.Should().Be("ORC-20251214ABC123");
    }

    [Fact]
    public void Create_EmptyCode_ShouldThrowException()
    {
        var act = () => BudgetCode.Create("");
        act.Should().Throw<ArgumentException>().WithMessage("*vazio*");
    }

    [Fact]
    public void Create_InvalidFormat_ShouldThrowException()
    {
        var act = () => BudgetCode.Create("INVALID");
        act.Should().Throw<ArgumentException>().WithMessage("*inválido*");
    }

    [Fact]
    public void ImplicitOperator_ShouldReturnValue()
    {
        var code = BudgetCode.Generate();
        string value = code;
        value.Should().StartWith("ORC-");
    }
}

