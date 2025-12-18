using AutoServiceFlow.Billing.Domain.Entities.IdempotencyEntities;
using FluentAssertions;

namespace AutoServiceFlow.Billing.Tests.Domain.Entities;

public class IdempotencyKeyTests
{
    [Fact]
    public void Create_ValidData_ShouldCreateIdempotencyKey()
    {
        var key = IdempotencyKey.Create("test-key-123", "hash123");

        key.Should().NotBeNull();
        key.Key.Should().Be("test-key-123");
        key.RequestHash.Should().Be("hash123");
        key.ExpiresAt.Should().BeAfter(key.CreatedAt);
    }

    [Fact]
    public void Create_EmptyKey_ShouldThrowException()
    {
        var act = () => IdempotencyKey.Create("", "hash");

        act.Should().Throw<ArgumentException>().WithMessage("*vazia*");
    }

    [Fact]
    public void Create_NullKey_ShouldThrowException()
    {
        var act = () => IdempotencyKey.Create(null!, "hash");

        act.Should().Throw<ArgumentException>().WithMessage("*vazia*");
    }

    [Fact]
    public void Create_KeyTooLong_ShouldThrowException()
    {
        var longKey = new string('a', 65);

        var act = () => IdempotencyKey.Create(longKey, "hash");

        act.Should().Throw<ArgumentException>().WithMessage("*64 caracteres*");
    }

    [Fact]
    public void SetResponse_ShouldUpdateResponseData()
    {
        var key = IdempotencyKey.Create("test-key", "hash");

        key.SetResponse("{\"id\":1}", 201);

        key.ResponseBody.Should().Be("{\"id\":1}");
        key.StatusCode.Should().Be(201);
    }

    [Fact]
    public void HasResponse_WithoutResponse_ShouldReturnFalse()
    {
        var key = IdempotencyKey.Create("test-key", "hash");

        key.HasResponse().Should().BeFalse();
    }

    [Fact]
    public void HasResponse_WithResponse_ShouldReturnTrue()
    {
        var key = IdempotencyKey.Create("test-key", "hash");
        key.SetResponse("{}", 200);

        key.HasResponse().Should().BeTrue();
    }

    [Fact]
    public void IsExpired_NewKey_ShouldReturnFalse()
    {
        var key = IdempotencyKey.Create("test-key", "hash");

        key.IsExpired().Should().BeFalse();
    }

    [Fact]
    public void ExpiresAt_ShouldBe24HoursAfterCreation()
    {
        var key = IdempotencyKey.Create("test-key", "hash");

        var expectedExpiry = key.CreatedAt.AddHours(24);
        key.ExpiresAt.Should().BeCloseTo(expectedExpiry, TimeSpan.FromSeconds(1));
    }
}

