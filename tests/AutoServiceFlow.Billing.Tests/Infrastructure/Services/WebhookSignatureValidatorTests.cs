using AutoServiceFlow.Billing.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace AutoServiceFlow.Billing.Tests.Infrastructure.Services;

public class WebhookSignatureValidatorTests
{
    private readonly ILogger<WebhookSignatureValidator> _logger;

    public WebhookSignatureValidatorTests()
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
    public void ValidateMercadoPagoSignature_WithNoSecretConfigured_ShouldReturnTrue()
    {
        var validator = CreateValidator(null);

        var result = validator.ValidateMercadoPagoSignature("any-signature", "request-id", "data-id", "timestamp");

        result.Should().BeTrue();
    }

    [Fact]
    public void ValidateMercadoPagoSignature_WithEmptySecretConfigured_ShouldReturnTrue()
    {
        var validator = CreateValidator("");

        var result = validator.ValidateMercadoPagoSignature("any-signature", "request-id", "data-id", "timestamp");

        result.Should().BeTrue();
    }

    [Fact]
    public void ValidateMercadoPagoSignature_WithSecretAndEmptySignature_ShouldReturnFalse()
    {
        var validator = CreateValidator("my-secret");

        var result = validator.ValidateMercadoPagoSignature("", "request-id", "data-id", "timestamp");

        result.Should().BeFalse();
    }

    [Fact]
    public void ValidateMercadoPagoSignature_WithSecretAndNullSignature_ShouldReturnFalse()
    {
        var validator = CreateValidator("my-secret");

        var result = validator.ValidateMercadoPagoSignature(null!, "request-id", "data-id", "timestamp");

        result.Should().BeFalse();
    }

    [Fact]
    public void ValidateMercadoPagoSignature_WithInvalidSignatureFormat_ShouldReturnFalse()
    {
        var validator = CreateValidator("my-secret");

        var result = validator.ValidateMercadoPagoSignature("invalid-format", "request-id", "data-id", "timestamp");

        result.Should().BeFalse();
    }

    [Fact]
    public void ValidateMercadoPagoSignature_WithMissingTimestampInSignature_ShouldReturnFalse()
    {
        var validator = CreateValidator("my-secret");

        var result = validator.ValidateMercadoPagoSignature("v1=abc123", "request-id", "data-id", "timestamp");

        result.Should().BeFalse();
    }

    [Fact]
    public void ValidateMercadoPagoSignature_WithMissingHashInSignature_ShouldReturnFalse()
    {
        var validator = CreateValidator("my-secret");
        var ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();

        var result = validator.ValidateMercadoPagoSignature($"ts={ts}", "request-id", "data-id", "timestamp");

        result.Should().BeFalse();
    }

    [Fact]
    public void ValidateMercadoPagoSignature_WithExpiredTimestamp_ShouldReturnFalse()
    {
        var validator = CreateValidator("my-secret");
        var expiredTs = DateTimeOffset.UtcNow.AddMinutes(-10).ToUnixTimeSeconds().ToString();

        var result = validator.ValidateMercadoPagoSignature($"ts={expiredTs},v1=abc123", "request-id", "data-id", "timestamp");

        result.Should().BeFalse();
    }

    [Fact]
    public void ValidateMercadoPagoSignature_WithInvalidHash_ShouldReturnFalse()
    {
        var validator = CreateValidator("my-secret");
        var ts = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();

        var result = validator.ValidateMercadoPagoSignature($"ts={ts},v1=invalid-hash", "request-id", "data-id", "timestamp");

        result.Should().BeFalse();
    }

    [Fact]
    public void ValidateMercadoPagoSignature_WithInvalidTimestampFormat_ShouldReturnFalse()
    {
        var validator = CreateValidator("my-secret");

        var result = validator.ValidateMercadoPagoSignature("ts=not-a-number,v1=abc123", "request-id", "data-id", "timestamp");

        result.Should().BeFalse();
    }
}
