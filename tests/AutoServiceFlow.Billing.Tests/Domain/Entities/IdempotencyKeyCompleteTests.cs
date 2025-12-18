using AutoServiceFlow.Billing.Domain.Entities.IdempotencyEntities;
using FluentAssertions;

namespace AutoServiceFlow.Billing.Tests.Domain.Entities;

public class IdempotencyKeyCompleteTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateKey()
    {
        var key = IdempotencyKey.Create("test-key", "hash-123");

        key.Should().NotBeNull();
        key.Key.Should().Be("test-key");
        key.RequestHash.Should().Be("hash-123");
    }

    [Fact]
    public void Create_ShouldSetCreatedAtToNow()
    {
        var before = DateTime.UtcNow;
        var key = IdempotencyKey.Create("test-key", "hash");
        var after = DateTime.UtcNow;

        key.CreatedAt.Should().BeOnOrAfter(before);
        key.CreatedAt.Should().BeOnOrBefore(after);
    }

    [Fact]
    public void Create_ShouldSetExpiresAt24HoursAfterCreation()
    {
        var key = IdempotencyKey.Create("test-key", "hash");
        
        var expectedExpiration = key.CreatedAt.AddHours(24);
        key.ExpiresAt.Should().BeCloseTo(expectedExpiration, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void SetResponse_ShouldSetResponseBodyAndStatusCode()
    {
        var key = IdempotencyKey.Create("test-key", "hash");

        key.SetResponse("{\"success\":true}", 200);

        key.ResponseBody.Should().Be("{\"success\":true}");
        key.StatusCode.Should().Be(200);
    }

    [Fact]
    public void HasResponse_BeforeSetResponse_ShouldReturnFalse()
    {
        var key = IdempotencyKey.Create("test-key", "hash");

        key.HasResponse().Should().BeFalse();
    }

    [Fact]
    public void HasResponse_AfterSetResponse_ShouldReturnTrue()
    {
        var key = IdempotencyKey.Create("test-key", "hash");
        key.SetResponse("{}", 200);

        key.HasResponse().Should().BeTrue();
    }

    [Fact]
    public void HasResponse_WithEmptyResponseBody_ShouldReturnTrue()
    {
        var key = IdempotencyKey.Create("test-key", "hash");
        key.SetResponse("", 200);

        key.HasResponse().Should().BeTrue();
    }

    [Fact]
    public void IsExpired_WhenCreatedRecently_ShouldReturnFalse()
    {
        var key = IdempotencyKey.Create("test-key", "hash");

        key.IsExpired().Should().BeFalse();
    }

    [Fact]
    public void MatchesHash_WithSameHash_ShouldReturnTrue()
    {
        var key = IdempotencyKey.Create("test-key", "my-hash");

        var result = key.RequestHash == "my-hash";

        result.Should().BeTrue();
    }

    [Fact]
    public void MatchesHash_WithDifferentHash_ShouldReturnFalse()
    {
        var key = IdempotencyKey.Create("test-key", "my-hash");

        var result = key.RequestHash == "different-hash";

        result.Should().BeFalse();
    }

    [Fact]
    public void SetResponse_MultipleTimes_ShouldOverwrite()
    {
        var key = IdempotencyKey.Create("test-key", "hash");
        key.SetResponse("{\"first\":true}", 200);
        key.SetResponse("{\"second\":true}", 201);

        key.ResponseBody.Should().Be("{\"second\":true}");
        key.StatusCode.Should().Be(201);
    }

    [Fact]
    public void Create_WithEmptyKey_ShouldThrow()
    {
        var act = () => IdempotencyKey.Create("", "hash");
        act.Should().Throw<ArgumentException>().WithMessage("*Chave de idempotência*vazia*");
    }

    [Fact]
    public void Create_WithWhitespaceKey_ShouldThrow()
    {
        var act = () => IdempotencyKey.Create("   ", "hash");
        act.Should().Throw<ArgumentException>().WithMessage("*Chave de idempotência*vazia*");
    }

    [Fact]
    public void Create_WithKeyTooLong_ShouldThrow()
    {
        var longKey = new string('x', 65);
        var act = () => IdempotencyKey.Create(longKey, "hash");
        act.Should().Throw<ArgumentException>().WithMessage("*64 caracteres*");
    }

    [Fact]
    public void Create_WithKeyExactly64Characters_ShouldWork()
    {
        var exactKey = new string('x', 64);
        var key = IdempotencyKey.Create(exactKey, "hash");
        key.Key.Should().Be(exactKey);
    }

    [Fact]
    public void SetResponse_WithLargeBody_ShouldWork()
    {
        var key = IdempotencyKey.Create("test-key", "hash");
        var largeBody = new string('x', 10000);

        key.SetResponse(largeBody, 200);

        key.ResponseBody.Should().Be(largeBody);
    }

    [Fact]
    public void SetResponse_WithDifferentStatusCodes_ShouldSetCorrectly()
    {
        var statusCodes = new[] { 200, 201, 400, 404, 500 };

        foreach (var statusCode in statusCodes)
        {
            var key = IdempotencyKey.Create($"key-{statusCode}", "hash");
            key.SetResponse("{}", statusCode);

            key.StatusCode.Should().Be(statusCode);
        }
    }

    [Fact]
    public void Create_DifferentKeys_ShouldHaveDifferentValues()
    {
        var key1 = IdempotencyKey.Create("key-1", "hash-1");
        var key2 = IdempotencyKey.Create("key-2", "hash-2");

        key1.Key.Should().NotBe(key2.Key);
        key1.RequestHash.Should().NotBe(key2.RequestHash);
    }
}
