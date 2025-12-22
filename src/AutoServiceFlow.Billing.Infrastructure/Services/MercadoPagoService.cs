using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using AutoServiceFlow.Billing.Application.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

#pragma warning disable IDE0052

namespace AutoServiceFlow.Billing.Infrastructure.Services;

public class MercadoPagoService : IMercadoPagoService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<MercadoPagoService> _logger;
    private readonly string _accessToken;
    private readonly bool _isSandbox;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public MercadoPagoService(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<MercadoPagoService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _accessToken = configuration["MercadoPago:AccessToken"] ?? string.Empty;
        
        var sandboxValue = configuration["MercadoPago:Sandbox"];
        _isSandbox = string.IsNullOrEmpty(sandboxValue) || !bool.TryParse(sandboxValue, out var parsed) || parsed;

        if (string.IsNullOrEmpty(_accessToken))
        {
            _logger.LogWarning("MercadoPago AccessToken não configurado. Usando modo simulado.");
        }
    }

    public async Task<MercadoPagoPaymentResult> CreatePaymentAsync(
        MercadoPagoPaymentRequest request, 
        CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(_accessToken))
        {
            return CreateSimulatedPayment(request);
        }

        try
        {
            var mpRequest = new MercadoPagoApiRequest
            {
                TransactionAmount = request.Amount,
                Description = request.Description,
                ExternalReference = request.ExternalReference,
                NotificationUrl = request.NotificationUrl,
                Payer = new PayerInfo
                {
                    Email = request.PayerEmail,
                    FirstName = request.PayerName.Split(' ').FirstOrDefault() ?? request.PayerName,
                    LastName = string.Join(" ", request.PayerName.Split(' ').Skip(1)),
                    Identification = new IdentificationInfo
                    {
                        Type = "CPF",
                        Number = request.PayerDocument
                    }
                },
                PaymentMethodId = MapPaymentMethod(request.PaymentMethodId)
            };

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_accessToken}");

            var response = await _httpClient.PostAsJsonAsync(
                "https://api.mercadopago.com/v1/payments",
                mpRequest,
                JsonOptions,
                ct);

            var content = await response.Content.ReadAsStringAsync(ct);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Erro ao criar pagamento no Mercado Pago: {StatusCode} - {Content}", 
                    response.StatusCode, content);
                
                return new MercadoPagoPaymentResult(
                    Success: false,
                    PaymentId: null,
                    Status: null,
                    PaymentUrl: null,
                    QrCode: null,
                    QrCodeBase64: null,
                    TicketUrl: null,
                    ErrorMessage: $"Erro {response.StatusCode}: {content}");
            }

            var mpResponse = JsonSerializer.Deserialize<MercadoPagoApiResponse>(content, JsonOptions);

            _logger.LogInformation(
                "Pagamento criado no Mercado Pago: Id={Id}, Status={Status}, ExternalRef={ExternalRef}",
                mpResponse?.Id, mpResponse?.Status, request.ExternalReference);

            return new MercadoPagoPaymentResult(
                Success: true,
                PaymentId: mpResponse?.Id?.ToString(),
                Status: mpResponse?.Status,
                PaymentUrl: mpResponse?.PointOfInteraction?.TransactionData?.TicketUrl,
                QrCode: mpResponse?.PointOfInteraction?.TransactionData?.QrCode,
                QrCodeBase64: mpResponse?.PointOfInteraction?.TransactionData?.QrCodeBase64,
                TicketUrl: mpResponse?.PointOfInteraction?.TransactionData?.TicketUrl,
                ErrorMessage: null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exceção ao criar pagamento no Mercado Pago");
            return new MercadoPagoPaymentResult(
                Success: false,
                PaymentId: null,
                Status: null,
                PaymentUrl: null,
                QrCode: null,
                QrCodeBase64: null,
                TicketUrl: null,
                ErrorMessage: ex.Message);
        }
    }

    public async Task<MercadoPagoPaymentStatus?> GetPaymentStatusAsync(
        string externalId, 
        CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(_accessToken))
        {
            return new MercadoPagoPaymentStatus(
                Id: externalId,
                Status: "approved",
                StatusDetail: "accredited",
                TransactionAmount: 0,
                DateApproved: DateTime.UtcNow);
        }

        try
        {
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_accessToken}");

            var response = await _httpClient.GetAsync(
                $"https://api.mercadopago.com/v1/payments/{externalId}",
                ct);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Pagamento não encontrado no Mercado Pago: {ExternalId}", externalId);
                return null;
            }

            var content = await response.Content.ReadAsStringAsync(ct);
            var mpResponse = JsonSerializer.Deserialize<MercadoPagoApiResponse>(content, JsonOptions);

            return new MercadoPagoPaymentStatus(
                Id: mpResponse?.Id?.ToString() ?? externalId,
                Status: mpResponse?.Status ?? "unknown",
                StatusDetail: mpResponse?.StatusDetail ?? string.Empty,
                TransactionAmount: mpResponse?.TransactionAmount,
                DateApproved: mpResponse?.DateApproved);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao consultar pagamento no Mercado Pago: {ExternalId}", externalId);
            return null;
        }
    }

    private MercadoPagoPaymentResult CreateSimulatedPayment(MercadoPagoPaymentRequest request)
    {
        var simulatedId = $"SIM-{Guid.NewGuid():N}".Substring(0, 20);
        
        _logger.LogInformation(
            "Pagamento SIMULADO criado: Id={Id}, Amount={Amount}, ExternalRef={ExternalRef}",
            simulatedId, request.Amount, request.ExternalReference);

        return new MercadoPagoPaymentResult(
            Success: true,
            PaymentId: simulatedId,
            Status: "pending",
            PaymentUrl: $"https://sandbox.mercadopago.com.br/checkout/v1/redirect?preference-id={simulatedId}",
            QrCode: null,
            QrCodeBase64: null,
            TicketUrl: null,
            ErrorMessage: null);
    }

    private static string MapPaymentMethod(string method) => method.ToLowerInvariant() switch
    {
        "pix" => "pix",
        "creditcard" or "credit_card" => "credit_card",
        "debitcard" or "debit_card" => "debit_card",
        "bankslip" or "bolbradesco" => "bolbradesco",
        _ => "pix"
    };

    private class MercadoPagoApiRequest
    {
        public decimal TransactionAmount { get; set; }
        public string Description { get; set; } = string.Empty;
        public string ExternalReference { get; set; } = string.Empty;
        public string? NotificationUrl { get; set; }
        public PayerInfo Payer { get; set; } = new();
        public string PaymentMethodId { get; set; } = "pix";
    }

    private class PayerInfo
    {
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public IdentificationInfo Identification { get; set; } = new();
    }

    private class IdentificationInfo
    {
        public string Type { get; set; } = "CPF";
        public string Number { get; set; } = string.Empty;
    }

    private class MercadoPagoApiResponse
    {
        public long? Id { get; set; }
        public string? Status { get; set; }
        public string? StatusDetail { get; set; }
        public decimal? TransactionAmount { get; set; }
        public DateTime? DateApproved { get; set; }
        public PointOfInteractionInfo? PointOfInteraction { get; set; }
    }

    private class PointOfInteractionInfo
    {
        public TransactionDataInfo? TransactionData { get; set; }
    }

    private class TransactionDataInfo
    {
        public string? QrCode { get; set; }
        public string? QrCodeBase64 { get; set; }
        public string? TicketUrl { get; set; }
    }
}

