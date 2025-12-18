using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.DTOs.PaymentDTOs;
using AutoServiceFlow.Billing.Application.Services;
using AutoServiceFlow.Billing.Domain.Entities.AuditEntities;
using AutoServiceFlow.Billing.Domain.Entities.PaymentEntities;
using AutoServiceFlow.Billing.Domain.Enums;
using AutoServiceFlow.Billing.Domain.Interfaces;
using AutoServiceFlow.Billing.Domain.Interfaces.BudgetInterfaces;
using AutoServiceFlow.Billing.Domain.Interfaces.PaymentInterfaces;
using AutoServiceFlow.Contracts.Events.Budgets;
using MassTransit;
using MediatR;

namespace AutoServiceFlow.Billing.Application.UseCases.Budgets.Commands.Approve;

public sealed class ApproveBudgetHandler : IRequestHandler<ApproveBudgetCommand, Result<PaymentResponseDTO>>
{
    private readonly IBudgetRepository _budgetRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;
    private readonly IPublishEndpoint _publishEndpoint;

    public ApproveBudgetHandler(
        IBudgetRepository budgetRepository,
        IPaymentRepository paymentRepository,
        IUnitOfWork unitOfWork,
        IAuditService auditService,
        IPublishEndpoint publishEndpoint)
    {
        _budgetRepository = budgetRepository;
        _paymentRepository = paymentRepository;
        _unitOfWork = unitOfWork;
        _auditService = auditService;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<Result<PaymentResponseDTO>> Handle(ApproveBudgetCommand command, CancellationToken ct)
    {
        var budget = await _budgetRepository.GetByIdAsync(command.BudgetId, ct)
            ?? throw new KeyNotFoundException("Orçamento não encontrado.");

        var previousStatus = budget.Status.ToString();
        var paymentMethod = Enum.Parse<PaymentMethod>(command.PaymentMethod, ignoreCase: true);
        var nowUtc = DateTime.UtcNow;

        budget.Approve(nowUtc);

        var payment = Payment.Create(
            budget.Id,
            budget.Code.Value,
            budget.OrderId,
            budget.OrderCode,
            budget.ClientId,
            budget.ClientName,
            budget.TotalAmount.Amount,
            paymentMethod,
            nowUtc);

        await _unitOfWork.ExecuteAsync(async _ =>
        {
            await _budgetRepository.UpdateAsync(budget, ct);
            await _paymentRepository.AddAsync(payment, ct);
        }, ct);

        await _publishEndpoint.Publish(new BudgetApprovedEvent
        {
            BudgetId = budget.Id,
            BudgetCode = budget.Code.Value,
            OrderId = budget.OrderId,
            OrderCode = budget.OrderCode,
            ClientId = budget.ClientId,
            ClientName = budget.ClientName,
            VehicleId = budget.VehicleId,
            VehicleDescription = budget.VehicleDescription,
            ApprovedValue = budget.TotalAmount.Amount,
            TotalAmount = budget.TotalAmount.Amount,
            PaymentId = payment.Id,
            PaymentCode = payment.Code.Value,
            PaymentMethod = paymentMethod.ToString(),
            ApprovedAt = nowUtc,
            CorrelationId = Guid.NewGuid()
        }, ct);

        await _auditService.LogAsync(
            "Budget",
            budget.Id.ToString(),
            AuditActions.BudgetApproved,
            oldValues: $"{{\"status\":\"{previousStatus}\"}}",
            newValues: $"{{\"status\":\"{budget.Status}\",\"paymentMethod\":\"{paymentMethod}\"}}",
            amount: budget.TotalAmount.Amount,
            additionalInfo: $"Orçamento {budget.Code.Value} aprovado. Pagamento {payment.Code.Value} criado.",
            ct: ct);

        await _auditService.LogAsync(
            "Payment",
            payment.Id.ToString(),
            AuditActions.PaymentCreated,
            newValues: $"{{\"budgetId\":\"{budget.Id}\",\"method\":\"{paymentMethod}\"}}",
            amount: payment.Amount.Amount,
            additionalInfo: $"Pagamento {payment.Code.Value} criado para orçamento {budget.Code.Value}",
            ct: ct);

        return Result.Success(MapToResponse(payment));
    }

    private static PaymentResponseDTO MapToResponse(Payment payment) => new(
        payment.Id,
        payment.Code.Value,
        payment.BudgetId,
        payment.BudgetCode,
        payment.OrderId,
        payment.OrderCode,
        payment.ClientId,
        payment.ClientName,
        payment.Amount.Amount,
        payment.Status.ToString(),
        payment.Method.ToString(),
        payment.ExternalId?.Value,
        payment.ExternalUrl,
        payment.FailureReason,
        payment.CreatedAt,
        payment.ProcessedAt,
        payment.CompletedAt);
}
