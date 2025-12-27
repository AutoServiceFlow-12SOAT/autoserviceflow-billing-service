using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.Dtos.BudgetDtos;
using AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;
using AutoServiceFlow.Billing.Domain.Interfaces;
using AutoServiceFlow.Billing.Domain.Interfaces.BudgetInterfaces;
using MediatR;

namespace AutoServiceFlow.Billing.Application.UseCases.Budgets.Commands.AddItem;

public sealed class AddBudgetItemHandler : IRequestHandler<AddBudgetItemCommand, Result<BudgetResponseDto>>
{
    private readonly IBudgetRepository _budgetRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AddBudgetItemHandler(IBudgetRepository budgetRepository, IUnitOfWork unitOfWork)
    {
        _budgetRepository = budgetRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<BudgetResponseDto>> Handle(AddBudgetItemCommand command, CancellationToken ct)
    {
        var budget = await _budgetRepository.GetByIdAsync(command.BudgetId, ct)
            ?? throw new KeyNotFoundException("Orçamento não encontrado.");

        var item = command.Item;
        if (item.Type.Equals("Service", StringComparison.OrdinalIgnoreCase))
        {
            budget.AddService(item.Name, item.Description, item.UnitPrice);
        }
        else
        {
            budget.AddPart(item.Name, item.Description, item.Quantity, item.UnitPrice);
        }

        await _unitOfWork.ExecuteAsync(async _ =>
        {
            await _budgetRepository.UpdateAsync(budget, ct);
        }, ct);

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

