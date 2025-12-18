using AutoServiceFlow.Billing.Domain.ValueObjects.Payments;
using FluentAssertions;

namespace AutoServiceFlow.Billing.Tests.Domain.ValueObjects;

public class PaymentCodeAdditionalTests
{
    [Fact]
    public void Generate_ShouldCreateValidCode()
    {
        var code = PaymentCode.Generate();

        code.Value.Should().StartWith("PAY-");
        code.Value.Should().HaveLength(18);
    }

    [Fact]
    public void Generate_MultipleCalls_ShouldCreateUniqueCodes()
    {
        var codes = Enumerable.Range(0, 10).Select(_ => PaymentCode.Generate()).ToList();

        codes.Select(c => c.Value).Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public void Create_WithValidCode_ShouldSucceed()
    {
        var code = PaymentCode.Create("PAY-20241216ABC123");

        code.Value.Should().Be("PAY-20241216ABC123");
    }

    [Fact]
    public void Create_WithLowercaseCode_ShouldThrowException()
    {
        var act = () => PaymentCode.Create("pay-20241216abc123");

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_WithEmptyValue_ShouldThrowException()
    {
        var act = () => PaymentCode.Create("");

        act.Should().Throw<ArgumentException>()
            .WithMessage("*vazio*");
    }

    [Fact]
    public void Create_WithInvalidFormat_ShouldThrowException()
    {
        var act = () => PaymentCode.Create("INVALID-CODE");

        act.Should().Throw<ArgumentException>()
            .WithMessage("*Formato*inválido*");
    }

    [Fact]
    public void Create_WithWrongPrefix_ShouldThrowException()
    {
        var act = () => PaymentCode.Create("BUD-20241216ABC123");

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void ImplicitConversion_ShouldReturnValue()
    {
        var code = PaymentCode.Generate();
        string value = code;

        value.Should().StartWith("PAY-");
    }

    [Fact]
    public void ToString_ShouldReturnValue()
    {
        var code = PaymentCode.Generate();

        code.ToString().Should().Be(code.Value);
    }

    [Fact]
    public void TwoCodes_WithSameValue_ShouldBeEqual()
    {
        var code1 = PaymentCode.Create("PAY-20241216ABC123");
        var code2 = PaymentCode.Create("PAY-20241216ABC123");

        code1.Should().Be(code2);
    }
}

