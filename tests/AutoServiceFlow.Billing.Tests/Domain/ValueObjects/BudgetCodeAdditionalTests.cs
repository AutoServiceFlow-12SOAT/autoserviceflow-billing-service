using AutoServiceFlow.Billing.Domain.ValueObjects.Budgets;
using FluentAssertions;

namespace AutoServiceFlow.Billing.Tests.Domain.ValueObjects;

public class BudgetCodeAdditionalTests
{
    [Fact]
    public void Generate_ShouldCreateValidCode()
    {
        var code = BudgetCode.Generate();

        code.Value.Should().StartWith("ORC-");
        code.Value.Should().HaveLength(18);
    }

    [Fact]
    public void Generate_MultipleCalls_ShouldCreateUniqueCodes()
    {
        var codes = Enumerable.Range(0, 10).Select(_ => BudgetCode.Generate()).ToList();

        codes.Select(c => c.Value).Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public void Create_WithValidCode_ShouldSucceed()
    {
        var code = BudgetCode.Create("ORC-20241216ABC123");

        code.Value.Should().Be("ORC-20241216ABC123");
    }

    [Fact]
    public void Create_WithEmptyValue_ShouldThrowException()
    {
        var act = () => BudgetCode.Create("");

        act.Should().Throw<ArgumentException>()
            .WithMessage("*vazio*");
    }

    [Fact]
    public void Create_WithInvalidFormat_ShouldThrowException()
    {
        var act = () => BudgetCode.Create("INVALID-CODE");

        act.Should().Throw<ArgumentException>()
            .WithMessage("*Formato*inválido*");
    }

    [Fact]
    public void Create_WithWrongPrefix_ShouldThrowException()
    {
        var act = () => BudgetCode.Create("PAY-20241216ABC123");

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void ImplicitConversion_ShouldReturnValue()
    {
        var code = BudgetCode.Generate();
        string value = code;

        value.Should().StartWith("ORC-");
    }

    [Fact]
    public void ToString_ShouldReturnValue()
    {
        var code = BudgetCode.Generate();

        code.ToString().Should().Be(code.Value);
    }

    [Fact]
    public void TwoCodes_WithSameValue_ShouldBeEqual()
    {
        var code1 = BudgetCode.Create("ORC-20241216ABC123");
        var code2 = BudgetCode.Create("ORC-20241216ABC123");

        code1.Should().Be(code2);
    }

    [Fact]
    public void TwoCodes_WithDifferentValues_ShouldNotBeEqual()
    {
        var code1 = BudgetCode.Generate();
        var code2 = BudgetCode.Generate();

        code1.Should().NotBe(code2);
    }
}

