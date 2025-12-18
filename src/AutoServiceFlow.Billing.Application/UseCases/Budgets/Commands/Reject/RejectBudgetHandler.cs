using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Domain.Interfaces;
using AutoServiceFlow.Billing.Domain.Interfaces.BudgetInterfaces;
using AutoServiceFlow.Contracts.Events.Budgets;
using MassTransit;
using MediatR;

namespace AutoServiceFlow.Billing.Application.UseCases.Budgets.Commands.Reject;

public sealed class RejectBudgetHandler : IRequestHandler<RejectBudgetCommand, Result>
{
    private readonly IBudgetRepository _budgetRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPublishEndpoint _publishEndpoint;

    public RejectBudgetHandler(
        IBudgetRepository budgetRepository,
        IUnitOfWork unitOfWork,
        IPublishEndpoint publishEndpoint)
    {
        _budgetRepository = budgetRepository;
        _unitOfWork = unitOfWork;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<Result> Handle(RejectBudgetCommand command, CancellationToken ct)
    {
        var budget = await _budgetRepository.GetByIdAsync(command.BudgetId, ct)
            ?? throw new KeyNotFoundException("Orçamento não encontrado.");

        var nowUtc = DateTime.UtcNow;
        budget.Reject(nowUtc, command.Reason);

        await _unitOfWork.ExecuteAsync(async _ =>
        {
            await _budgetRepository.UpdateAsync(budget, ct);
        }, ct);

        await _publishEndpoint.Publish(new BudgetRejectedEvent
        {
            BudgetId = budget.Id,
            BudgetCode = budget.Code.Value,
            OrderId = budget.OrderId,
            OrderCode = budget.OrderCode,
            ClientId = budget.ClientId,
            Reason = command.Reason ?? "Rejeitado pelo cliente",
            RejectedAt = nowUtc,
            CorrelationId = Guid.NewGuid()
        }, ct);

        return Result.Success();
    }
}
