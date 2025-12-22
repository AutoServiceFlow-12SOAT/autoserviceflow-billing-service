using System.Net;
using System.Text;
using System.Text.Json;
using AutoServiceFlow.Billing.Application.Services;
using AutoServiceFlow.Billing.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace AutoServiceFlow.Billing.Tests.Infrastructure.Services;

public class MercadoPagoServiceTests
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<MercadoPagoService> _logger;

    public MercadoPagoServiceTests()
    {
        _configuration = Substitute.For<IConfiguration>();
        _logger = Substitute.For<ILogger<MercadoPagoService>>();
    }

    [Fact]
    public async Task CreatePaymentAsync_WithoutAccessToken_ShouldReturnSimulatedPayment()
    {
        _configuration["MercadoPago:AccessToken"].Returns(string.Empty);
        
        var httpClient = new HttpClient();
        var service = new MercadoPagoService(httpClient, _configuration, _logger);

        var request = new MercadoPagoPaymentRequest(
            Amount: 100.00m,
            Description: "Test Payment",
            ExternalReference: "PAY-001",
            PayerEmail: "test@email.com",
            PayerName: "Test User",
            PayerDocument: "12345678901",
            PaymentMethodId: "pix",
            NotificationUrl: "https://webhook.test.com");

        var result = await service.CreatePaymentAsync(request);

        result.Success.Should().BeTrue();
        result.PaymentId.Should().StartWith("SIM-");
        result.Status.Should().Be("pending");
        result.PaymentUrl.Should().Contain("sandbox.mercadopago");
        result.ErrorMessage.Should().BeNull();
    }

    [Fact]
    public async Task GetPaymentStatusAsync_WithoutAccessToken_ShouldReturnSimulatedStatus()
    {
        _configuration["MercadoPago:AccessToken"].Returns(string.Empty);
        
        var httpClient = new HttpClient();
        var service = new MercadoPagoService(httpClient, _configuration, _logger);

        var result = await service.GetPaymentStatusAsync("123456");

        result.Should().NotBeNull();
        result!.Status.Should().Be("approved");
        result.StatusDetail.Should().Be("accredited");
    }

    [Fact]
    public async Task CreatePaymentAsync_WithAccessToken_ApiError_ShouldReturnFailure()
    {
        _configuration["MercadoPago:AccessToken"].Returns("TEST-ACCESS-TOKEN");
        _configuration["MercadoPago:Sandbox"].Returns("true");
        
        var handler = new MockHttpMessageHandler(
            new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent("{\"message\":\"Invalid request\"}", Encoding.UTF8, "application/json")
            });
        var httpClient = new HttpClient(handler);
        
        var service = new MercadoPagoService(httpClient, _configuration, _logger);

        var request = new MercadoPagoPaymentRequest(
            Amount: 100.00m,
            Description: "Test Payment",
            ExternalReference: "PAY-001",
            PayerEmail: "test@email.com",
            PayerName: "Test User",
            PayerDocument: "12345678901",
            PaymentMethodId: "pix",
            NotificationUrl: "https://webhook.test.com");

        var result = await service.CreatePaymentAsync(request);

        result.Success.Should().BeFalse();
        result.ErrorMessage.Should().Contain("BadRequest");
    }

    [Fact]
    public async Task CreatePaymentAsync_WithAccessToken_Success_ShouldReturnPaymentInfo()
    {
        _configuration["MercadoPago:AccessToken"].Returns("TEST-ACCESS-TOKEN");
        _configuration["MercadoPago:Sandbox"].Returns("true");

        var mpResponse = new
        {
            id = 123456789L,
            status = "pending",
            status_detail = "pending_waiting_payment",
            transaction_amount = 100.00m,
            point_of_interaction = new
            {
                transaction_data = new
                {
                    qr_code = "00020126580014br.gov.bcb.pix...",
                    qr_code_base64 = "iVBORw0KGgoAAAANSUhEUgAAA...",
                    ticket_url = "https://www.mercadopago.com.br/sandbox/payments/123456789"
                }
            }
        };

        var handler = new MockHttpMessageHandler(
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    JsonSerializer.Serialize(mpResponse, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower }),
                    Encoding.UTF8,
                    "application/json")
            });
        var httpClient = new HttpClient(handler);
        
        var service = new MercadoPagoService(httpClient, _configuration, _logger);

        var request = new MercadoPagoPaymentRequest(
            Amount: 100.00m,
            Description: "Test Payment",
            ExternalReference: "PAY-001",
            PayerEmail: "test@email.com",
            PayerName: "Test User",
            PayerDocument: "12345678901",
            PaymentMethodId: "pix",
            NotificationUrl: "https://webhook.test.com");

        var result = await service.CreatePaymentAsync(request);

        result.Success.Should().BeTrue();
        result.PaymentId.Should().Be("123456789");
        result.Status.Should().Be("pending");
    }

    private class MockHttpMessageHandler : HttpMessageHandler
    {
        private readonly HttpResponseMessage _response;

        public MockHttpMessageHandler(HttpResponseMessage response)
        {
            _response = response;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return Task.FromResult(_response);
        }
    }
}

