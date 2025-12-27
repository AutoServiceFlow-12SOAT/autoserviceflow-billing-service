using AutoServiceFlow.Billing.Application.Contracts.Dtos.PaymentDtos;
using AutoServiceFlow.Billing.Application.Services;
using AutoServiceFlow.Billing.Application.UseCases.Payments.Commands.ProcessWebhook;
using MediatR;

namespace AutoServiceFlow.Billing.Api.Endpoints.Webhooks;

public static class WebhookEndpoints
{
    public static void MapWebhookEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/webhooks")
            .WithTags("Webhooks")
            .RequireRateLimiting("webhooks");

        group.MapPost("/mercadopago", async (
            HttpContext context,
            WebhookPayloadDto payload,
            ISender sender,
            IWebhookSignatureValidator signatureValidator,
            ILoggerFactory loggerFactory) =>
        {
            var logger = loggerFactory.CreateLogger("Webhooks");
            
            var signature = context.Request.Headers["x-signature"].FirstOrDefault();
            var requestId = context.Request.Headers["x-request-id"].FirstOrDefault() ?? string.Empty;
            var dataId = payload.Data?.Id ?? string.Empty;
            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();

            if (!signatureValidator.ValidateMercadoPagoSignature(signature ?? string.Empty, requestId, dataId, timestamp))
            {
                logger.LogWarning("Webhook rejeitado: assinatura inválida");
                return Results.Unauthorized();
            }

            logger.LogInformation("Webhook recebido: Type={Type}, Action={Action}, DataId={DataId}",
                payload.Type, payload.Action, dataId);

            var result = await sender.Send(new ProcessWebhookCommand(payload));
            return result.IsSuccess
                ? Results.Ok()
                : Results.BadRequest(new { error = result.Error });
        })
        .WithName("MercadoPagoWebhook")
        .AllowAnonymous();
    }
}
