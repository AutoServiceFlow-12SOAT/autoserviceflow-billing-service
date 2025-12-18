using AutoServiceFlow.Billing.Api.Endpoints.Budgets;
using AutoServiceFlow.Billing.Api.Endpoints.Payments;
using AutoServiceFlow.Billing.Api.Endpoints.Webhooks;

namespace AutoServiceFlow.Billing.Api.Configurations;

public static class EndpointExtensions
{
    public static void MapApiEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapBudgetEndpoints();
        app.MapPaymentEndpoints();
        app.MapWebhookEndpoints();
    }
}

