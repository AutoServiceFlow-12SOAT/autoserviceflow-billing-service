using AutoServiceFlow.Billing.Application.Contracts.DTOs.PaymentDTOs;
using AutoServiceFlow.Billing.Application.UseCases.Payments.Commands.Create;
using AutoServiceFlow.Billing.Application.UseCases.Payments.Queries.GetById;
using AutoServiceFlow.Billing.Application.UseCases.Payments.Queries.GetByOrderId;
using AutoServiceFlow.Billing.Application.UseCases.Payments.Queries.List;
using MediatR;

namespace AutoServiceFlow.Billing.Api.Endpoints.Payments;

public static class PaymentEndpoints
{
    public static void MapPaymentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/payments")
            .WithTags("Payments")
            .RequireRateLimiting("payments")
            .RequireAuthorization();

        group.MapGet("/", async (int page, int pageSize, ISender sender) =>
        {
            var result = await sender.Send(new ListPaymentsQuery(page, pageSize));
            return Results.Ok(result);
        })
        .WithName("ListPayments")
        .Produces<PaymentListResponseDTO>()
        .RequireAuthorization("TechnicianOrAdmin");

        group.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetPaymentByIdQuery(id));
            return Results.Ok(result);
        })
        .WithName("GetPaymentById")
        .Produces<PaymentResponseDTO>()
        .RequireAuthorization("Authenticated");

        group.MapGet("/order/{orderId:guid}", async (Guid orderId, int page, int pageSize, ISender sender) =>
        {
            var result = await sender.Send(new GetPaymentsByOrderIdQuery(orderId, page, pageSize));
            return Results.Ok(result);
        })
        .WithName("GetPaymentsByOrderId")
        .Produces<PaymentListResponseDTO>()
        .RequireAuthorization("Authenticated");

        group.MapPost("/", async (PaymentRequestDTO request, ISender sender) =>
        {
            var result = await sender.Send(new CreatePaymentCommand(request));
            return result.IsSuccess
                ? Results.Created($"/api/payments/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        })
        .WithName("CreatePayment")
        .Produces<PaymentResponseDTO>(StatusCodes.Status201Created)
        .RequireAuthorization("TechnicianOrAdmin");
    }
}
