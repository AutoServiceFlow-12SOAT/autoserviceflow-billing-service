using System.Security.Cryptography;
using System.Text;
using AutoServiceFlow.Billing.Application.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AutoServiceFlow.Billing.Infrastructure.Services;

public sealed class WebhookSignatureValidator : IWebhookSignatureValidator
{
    private readonly string _webhookSecret;
    private readonly ILogger<WebhookSignatureValidator> _logger;
    private readonly bool _isEnabled;

    public WebhookSignatureValidator(IConfiguration configuration, ILogger<WebhookSignatureValidator> logger)
    {
        _webhookSecret = configuration["MercadoPago:WebhookSecret"] ?? string.Empty;
        _isEnabled = !string.IsNullOrEmpty(_webhookSecret);
        _logger = logger;

        if (!_isEnabled)
        {
            _logger.LogWarning("Validação de assinatura do Mercado Pago está desabilitada. Configure 'MercadoPago:WebhookSecret'.");
        }
    }

    public bool ValidateMercadoPagoSignature(string signature, string requestId, string dataId, string timestamp)
    {
        if (!_isEnabled)
        {
            _logger.LogWarning("Webhook recebido sem validação de assinatura (secret não configurado)");
            return true;
        }

        if (string.IsNullOrEmpty(signature))
        {
            _logger.LogWarning("Webhook recebido sem assinatura");
            return false;
        }

        try
        {
            var parts = signature.Split(',')
                .Select(p => p.Trim().Split('='))
                .Where(p => p.Length == 2)
                .ToDictionary(p => p[0], p => p[1]);

            if (!parts.TryGetValue("ts", out var signatureTimestamp) ||
                !parts.TryGetValue("v1", out var signatureHash))
            {
                _logger.LogWarning("Formato de assinatura inválido: {Signature}", signature);
                return false;
            }

            if (!ValidateTimestamp(signatureTimestamp))
            {
                _logger.LogWarning("Timestamp do webhook expirado ou inválido: {Timestamp}", signatureTimestamp);
                return false;
            }

            var manifest = $"id:{dataId};request-id:{requestId};ts:{signatureTimestamp};";
            var expectedHash = ComputeHmacSha256(manifest, _webhookSecret);

            if (!SecureCompare(expectedHash, signatureHash))
            {
                _logger.LogWarning("Assinatura do webhook inválida");
                return false;
            }

            _logger.LogInformation("Assinatura do webhook validada com sucesso");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao validar assinatura do webhook");
            return false;
        }
    }

    private static bool ValidateTimestamp(string timestamp)
    {
        if (!long.TryParse(timestamp, out var ts))
            return false;

        var webhookTime = DateTimeOffset.FromUnixTimeSeconds(ts);
        var now = DateTimeOffset.UtcNow;
        var difference = now - webhookTime;

        return difference.TotalMinutes <= 5;
    }

    private static string ComputeHmacSha256(string data, string secret)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
        return Convert.ToHexStringLower(hash);
    }

    private static bool SecureCompare(string a, string b)
    {
        if (a.Length != b.Length)
            return false;

        var result = 0;
        for (int i = 0; i < a.Length; i++)
        {
            result |= a[i] ^ b[i];
        }
        return result == 0;
    }
}

