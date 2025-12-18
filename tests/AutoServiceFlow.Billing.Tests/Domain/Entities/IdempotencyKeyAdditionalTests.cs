using AutoServiceFlow.Billing.Domain.Entities.IdempotencyEntities;
using FluentAssertions;

namespace AutoServiceFlow.Billing.Tests.Domain.Entities;

public class IdempotencyKeyAdditionalTests
{
    [Fact]
    public void Create_WithValidKey_ShouldCreateInstance()
    {
        var key = IdempotencyKey.Create("test-key-123", "hash123");

        key.Should().NotBeNull();
        key.Key.Should().Be("test-key-123");
        key.RequestHash.Should().Be("hash123");
        key.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        key.ExpiresAt.Should().BeCloseTo(DateTime.UtcNow.AddHours(24), TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Create_WithEmptyKey_ShouldThrowException()
    {
        var act = () => IdempotencyKey.Create("", "hash");

        act.Should().Throw<ArgumentException>()
            .WithMessage("*Chave de idempotência*vazia*");
    }

    [Fact]
    public void Create_WithWhitespaceKey_ShouldThrowException()
    {
        var act = () => IdempotencyKey.Create("   ", "hash");

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Create_WithKeyOver64Chars_ShouldThrowException()
    {
        var longKey = new string('a', 65);

        var act = () => IdempotencyKey.Create(longKey, "hash");

        act.Should().Throw<ArgumentException>()
            .WithMessage("*64 caracteres*");
    }

    [Fact]
    public void Create_WithKeyExactly64Chars_ShouldSucceed()
    {
        var key64 = new string('a', 64);

        var key = IdempotencyKey.Create(key64, "hash");

        key.Key.Should().HaveLength(64);
    }

    [Fact]
    public void SetResponse_ShouldUpdateResponseAndStatusCode()
    {
        var key = IdempotencyKey.Create("key", "hash");

        key.SetResponse("{\"id\":1}", 201);

        key.ResponseBody.Should().Be("{\"id\":1}");
        key.StatusCode.Should().Be(201);
    }

    [Fact]
    public void IsExpired_WhenNotExpired_ShouldReturnFalse()
    {
        var key = IdempotencyKey.Create("key", "hash");

        key.IsExpired().Should().BeFalse();
    }

    [Fact]
    public void HasResponse_WhenNoResponse_ShouldReturnFalse()
    {
        var key = IdempotencyKey.Create("key", "hash");

        key.HasResponse().Should().BeFalse();
    }

    [Fact]
    public void HasResponse_WhenHasResponse_ShouldReturnTrue()
    {
        var key = IdempotencyKey.Create("key", "hash");
        key.SetResponse("response", 200);

        key.HasResponse().Should().BeTrue();
    }

    [Fact]
    public void ExpiresAt_ShouldBe24HoursAfterCreation()
    {
        var before = DateTime.UtcNow.AddHours(24);
        var key = IdempotencyKey.Create("key", "hash");
        var after = DateTime.UtcNow.AddHours(24);

        key.ExpiresAt.Should().BeOnOrAfter(before.AddSeconds(-1));
        key.ExpiresAt.Should().BeOnOrBefore(after.AddSeconds(1));
    }
}

