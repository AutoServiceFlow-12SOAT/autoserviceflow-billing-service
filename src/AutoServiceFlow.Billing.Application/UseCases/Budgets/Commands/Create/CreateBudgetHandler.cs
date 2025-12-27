using System.Text.Json;
using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.Dtos.BudgetDtos;
using AutoServiceFlow.Billing.Application.Services;
using AutoServiceFlow.Billing.Domain.Entities.AuditEntities;
using AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;
using AutoServiceFlow.Billing.Domain.Interfaces;
using AutoServiceFlow.Billing.Domain.Interfaces.BudgetInterfaces;
using MediatR;

namespace AutoServiceFlow.Billing.Application.UseCases.Budgets.Commands.Create;

public sealed class CreateBudgetHandler : IRequestHandler<CreateBudgetCommand, Result<BudgetResponseDto>>
{
    private readonly IBudgetRepository _budgetRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;

    public CreateBudgetHandler(
        IBudgetRepository budgetRepository,
        IUnitOfWork unitOfWork,
        IAuditService auditService)
    {
        _budgetRepository = budgetRepository;
        _unitOfWork = unitOfWork;
        _auditService = auditService;
    }

    public async Task<Result<BudgetResponseDto>> Handle(CreateBudgetCommand command, CancellationToken ct)
    {
        var request = command.Request;

        var existingBudget = await _budgetRepository.GetByOrderIdAsync(request.OrderId, ct);
        if (existingBudget is not null)
            throw new InvalidOperationException("Já existe um orçamento para esta ordem de serviço.");

        var budget = Budget.Create(
            request.OrderId,
            request.OrderCode,
            request.ClientId,
            request.ClientName,
            request.ClientEmail,
            request.VehicleId,
            request.VehicleDescription,
            DateTime.UtcNow);

        await _unitOfWork.ExecuteAsync(async _ =>
        {
            await _budgetRepository.AddAsync(budget, ct);
        }, ct);

        await _auditService.LogAsync(
            "Budget",
            budget.Id.ToString(),
            AuditActions.BudgetCreated,
            newValues: JsonSerializer.Serialize(new
            {
                budget.OrderId,
                budget.OrderCode,
                budget.ClientId,
                budget.ClientName
            }),
            additionalInfo: $"Orçamento {budget.Code.Value} criado para ordem {budget.OrderCode}",
            ct: ct);

        return Result.Success(MapToResponse(budget));
    }

    private static BudgetResponseDto MapToResponse(Budget budget) => new(
        budget.Id,
        budget.Code.Value,
        budget.OrderId,
        budget.OrderCode,
        budget.ClientId,
        budget.ClientName,
        budget.ClientEmail,
        budget.VehicleId,
        budget.VehicleDescription,
        budget.Status.ToString(),
        budget.TotalAmount.Amount,
        budget.Notes,
        budget.CreatedAt,
        budget.ApprovedAt,
        budget.RejectedAt,
        budget.ExpiresAt,
        budget.Items.Select(i => new BudgetItemDto(
            i.Id,
            i.Type,
            i.Name,
            i.Description,
            i.Quantity,
            i.UnitPrice.Amount,
            i.TotalPrice.Amount)));
}
