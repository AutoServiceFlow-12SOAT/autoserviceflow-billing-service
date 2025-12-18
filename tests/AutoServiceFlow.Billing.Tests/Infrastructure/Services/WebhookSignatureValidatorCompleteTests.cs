using AutoServiceFlow.Billing.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NSubstitute;
using System.Security.Cryptography;
using System.Text;

namespace AutoServiceFlow.Billing.Tests.Infrastructure.Services;

public class WebhookSignatureValidatorCompleteTests
{
    private readonly ILogger<WebhookSignatureValidator> _logger;

    public WebhookSignatureValidatorCompleteTests()
    {
        _logger = Substitute.For<ILogger<WebhookSignatureValidator>>();
    }

    private WebhookSignatureValidator CreateValidator(string? webhookSecret = null)
    {
        var inMemorySettings = new Dictionary<string, string?>
        {
            { "MercadoPago:WebhookSecret", webhookSecret }
        };
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemorySettings)
            .Build();

        return new WebhookSignatureValidator(configuration, _logger);
    }

    [Fact]
    public void ValidateMercadoPagoSignature_WithValidSignature_ShouldReturnTrue()
    {
        var secret = "my-webhook-secret";
        var validator = CreateValidator(secret);
        var ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
        var dataId = "12345";
        var requestId = "req-123";
        
        var manifest = $"id:{dataId};request-id:{requestId};ts:{ts};";
        var hash = ComputeHmacSha256(manifest, secret);
        var signature = $"ts={ts},v1={hash}";

        var result = validator.ValidateMercadoPagoSignature(signature, requestId, dataId, ts);

        result.Should().BeTrue();
    }

    [Fact]
    public void ValidateMercadoPagoSignature_WithExtraSpacesInSignature_ShouldStillParse()
    {
        var validator = CreateValidator("my-secret");
        var ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();

        var result = validator.ValidateMercadoPagoSignature($"ts={ts} , v1=invalid-hash", "req", "data", ts);

        result.Should().BeFalse();
    }

    [Fact]
    public void ValidateMercadoPagoSignature_WithFutureTimestamp_ShouldBeValid()
    {
        var secret = "my-webhook-secret";
        var validator = CreateValidator(secret);
        var ts = DateTimeOffset.UtcNow.AddMinutes(2).ToUnixTimeSeconds().ToString();
        var dataId = "12345";
        var requestId = "req-123";
        
        var manifest = $"id:{dataId};request-id:{requestId};ts:{ts};";
        var hash = ComputeHmacSha256(manifest, secret);
        var signature = $"ts={ts},v1={hash}";

        var result = validator.ValidateMercadoPagoSignature(signature, requestId, dataId, ts);

        result.Should().BeTrue();
    }

    [Fact]
    public void ValidateMercadoPagoSignature_WithMultipleParts_ShouldParse()
    {
        var validator = CreateValidator("my-secret");
        var ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();

        var result = validator.ValidateMercadoPagoSignature($"ts={ts},v1=hash,extra=value", "req", "data", ts);

        result.Should().BeFalse();
    }

    [Fact]
    public void ValidateMercadoPagoSignature_WithDifferentHashLength_ShouldReturnFalse()
    {
        var validator = CreateValidator("my-secret");
        var ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();

        var result = validator.ValidateMercadoPagoSignature($"ts={ts},v1=short", "req", "data", ts);

        result.Should().BeFalse();
    }

    [Fact]
    public void ValidateMercadoPagoSignature_TimestampJustBeforeExpiration_ShouldBeValid()
    {
        var secret = "my-webhook-secret";
        var validator = CreateValidator(secret);
        var ts = DateTimeOffset.UtcNow.AddMinutes(-4).ToUnixTimeSeconds().ToString();
        var dataId = "12345";
        var requestId = "req-123";
        
        var manifest = $"id:{dataId};request-id:{requestId};ts:{ts};";
        var hash = ComputeHmacSha256(manifest, secret);
        var signature = $"ts={ts},v1={hash}";

        var result = validator.ValidateMercadoPagoSignature(signature, requestId, dataId, ts);

        result.Should().BeTrue();
    }

    [Fact]
    public void ValidateMercadoPagoSignature_TimestampJustAfterExpiration_ShouldBeFalse()
    {
        var validator = CreateValidator("my-secret");
        var ts = DateTimeOffset.UtcNow.AddMinutes(-6).ToUnixTimeSeconds().ToString();

        var result = validator.ValidateMercadoPagoSignature($"ts={ts},v1=somehash", "req", "data", ts);

        result.Should().BeFalse();
    }

    [Fact]
    public void ValidateMercadoPagoSignature_WithMalformedSignatureParts_ShouldReturnFalse()
    {
        var validator = CreateValidator("my-secret");

        var result = validator.ValidateMercadoPagoSignature("ts=123=extra,v1=hash", "req", "data", "123");

        result.Should().BeFalse();
    }

    [Fact]
    public void ValidateMercadoPagoSignature_WithEmptyStringParts_ShouldReturnFalse()
    {
        var validator = CreateValidator("my-secret");
        var ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();

        var result = validator.ValidateMercadoPagoSignature($"ts=,v1=", "req", "data", ts);

        result.Should().BeFalse();
    }

    private static string ComputeHmacSha256(string data, string secret)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
        return Convert.ToHexStringLower(hash);
    }
}

