using AutoServiceFlow.Billing.Domain.ValueObjects.Payments;
using FluentAssertions;

namespace AutoServiceFlow.Billing.Tests.Domain.ValueObjects;

public class ExternalPaymentIdAdditionalTests
{
    [Fact]
    public void Create_WithValidId_ShouldSucceed()
    {
        var id = ExternalPaymentId.Create("ext-12345");

        id.Value.Should().Be("ext-12345");
    }

    [Fact]
    public void Create_WithEmptyValue_ShouldThrowException()
    {
        var act = () => ExternalPaymentId.Create("");

        act.Should().Throw<ArgumentException>()
            .WithMessage("*vazio*");
    }

    [Fact]
    public void Create_WithWhitespace_ShouldThrowException()
    {
        var act = () => ExternalPaymentId.Create("   ");

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_WithOver100Chars_ShouldThrowException()
    {
        var longId = new string('x', 101);

        var act = () => ExternalPaymentId.Create(longId);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*100 caracteres*");
    }

    [Fact]
    public void Create_WithExactly100Chars_ShouldSucceed()
    {
        var id100 = new string('x', 100);

        var id = ExternalPaymentId.Create(id100);

        id.Value.Should().HaveLength(100);
    }

    [Fact]
    public void ImplicitConversion_ShouldReturnValue()
    {
        var id = ExternalPaymentId.Create("test-id");
        string value = id;

        value.Should().Be("test-id");
    }

    [Fact]
    public void ToString_ShouldReturnValue()
    {
        var id = ExternalPaymentId.Create("my-id");

        id.ToString().Should().Be("my-id");
    }

    [Fact]
    public void TwoIds_WithSameValue_ShouldBeEqual()
    {
        var id1 = ExternalPaymentId.Create("same-id");
        var id2 = ExternalPaymentId.Create("same-id");

        id1.Should().Be(id2);
    }

    [Fact]
    public void TwoIds_WithDifferentValues_ShouldNotBeEqual()
    {
        var id1 = ExternalPaymentId.Create("id-1");
        var id2 = ExternalPaymentId.Create("id-2");

        id1.Should().NotBe(id2);
    }
}

