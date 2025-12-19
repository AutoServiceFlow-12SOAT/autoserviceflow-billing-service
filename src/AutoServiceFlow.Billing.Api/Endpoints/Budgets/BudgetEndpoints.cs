using AutoServiceFlow.Billing.Application.Contracts.DTOs.BudgetDTOs;
using AutoServiceFlow.Billing.Application.UseCases.Budgets.Commands.AddItem;
using AutoServiceFlow.Billing.Application.UseCases.Budgets.Commands.Approve;
using AutoServiceFlow.Billing.Application.UseCases.Budgets.Commands.Create;
using AutoServiceFlow.Billing.Application.UseCases.Budgets.Commands.Reject;
using AutoServiceFlow.Billing.Application.UseCases.Budgets.Queries.GetByCode;
using AutoServiceFlow.Billing.Application.UseCases.Budgets.Queries.GetById;
using AutoServiceFlow.Billing.Application.UseCases.Budgets.Queries.GetByOrderId;
using AutoServiceFlow.Billing.Application.UseCases.Budgets.Queries.List;
using MediatR;

namespace AutoServiceFlow.Billing.Api.Endpoints.Budgets;

public static class BudgetEndpoints
{
    public static void MapBudgetEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/budgets")
            .WithTags("Budgets")
            .RequireRateLimiting("budgets")
            .RequireAuthorization();

        group.MapGet("/", async (int page, int pageSize, ISender sender) =>
        {
            var result = await sender.Send(new ListBudgetsQuery(page, pageSize));
            return Results.Ok(result);
        })
        .WithName("ListBudgets")
        .Produces<BudgetListResponseDTO>()
        .RequireAuthorization("TechnicianOrAdmin");

        group.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetBudgetByIdQuery(id));
            return Results.Ok(result);
        })
        .WithName("GetBudgetById")
        .Produces<BudgetResponseDTO>()
        .RequireAuthorization("Authenticated");

        group.MapGet("/code/{code}", async (string code, ISender sender) =>
        {
            var result = await sender.Send(new GetBudgetByCodeQuery(code));
            return Results.Ok(result);
        })
        .WithName("GetBudgetByCode")
        .Produces<BudgetResponseDTO>()
        .RequireAuthorization("Authenticated");

        group.MapGet("/order/{orderId:guid}", async (Guid orderId, ISender sender) =>
        {
            var result = await sender.Send(new GetBudgetByOrderIdQuery(orderId));
            return Results.Ok(result);
        })
        .WithName("GetBudgetByOrderId")
        .Produces<BudgetResponseDTO>()
        .RequireAuthorization("Authenticated");

        group.MapPost("/", async (BudgetRequestDTO request, ISender sender) =>
        {
            var result = await sender.Send(new CreateBudgetCommand(request));
            return result.IsSuccess
                ? Results.Created($"/api/budgets/{result.Value!.Id}", result.Value)
                : Results.BadRequest(new { error = result.Error });
        })
        .WithName("CreateBudget")
        .Produces<BudgetResponseDTO>(StatusCodes.Status201Created)
        .RequireAuthorization("TechnicianOrAdmin");

        group.MapPost("/{id:guid}/items", async (Guid id, AddBudgetItemDTO item, ISender sender) =>
        {
            var result = await sender.Send(new AddBudgetItemCommand(id, item));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        })
        .WithName("AddBudgetItem")
        .Produces<BudgetResponseDTO>()
        .RequireAuthorization("TechnicianOrAdmin");

        group.MapPost("/{id:guid}/approve", async (Guid id, ApproveBudgetDTO request, ISender sender) =>
        {
            var result = await sender.Send(new ApproveBudgetCommand(id, request.PaymentMethod));
            return result.IsSuccess
                ? Results.Ok(result.Value)
                : Results.BadRequest(new { error = result.Error });
        })
        .WithName("ApproveBudget")
        .RequireAuthorization("Authenticated");

        group.MapPost("/{id:guid}/reject", async (Guid id, RejectBudgetDTO request, ISender sender) =>
        {
            var result = await sender.Send(new RejectBudgetCommand(id, request.Reason));
            return result.IsSuccess
                ? Results.NoContent()
                : Results.BadRequest(new { error = result.Error });
        })
        .WithName("RejectBudget")
        .RequireAuthorization("Authenticated");
    }
}
