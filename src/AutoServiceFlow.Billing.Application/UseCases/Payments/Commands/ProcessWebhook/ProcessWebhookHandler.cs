using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Domain.Interfaces;
using AutoServiceFlow.Billing.Domain.Interfaces.PaymentInterfaces;
using AutoServiceFlow.Contracts.Events.Payments;
using MassTransit;
using MediatR;

namespace AutoServiceFlow.Billing.Application.UseCases.Payments.Commands.ProcessWebhook;

public sealed class ProcessWebhookHandler : IRequestHandler<ProcessWebhookCommand, Result>
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPublishEndpoint _publishEndpoint;

    public ProcessWebhookHandler(
        IPaymentRepository paymentRepository,
        IUnitOfWork unitOfWork,
        IPublishEndpoint publishEndpoint)
    {
        _paymentRepository = paymentRepository;
        _unitOfWork = unitOfWork;
        _publishEndpoint = publishEndpoint;
    }

    public async Task<Result> Handle(ProcessWebhookCommand command, CancellationToken ct)
    {
        var payload = command.Payload;

        if (payload.Type != "payment")
            return Result.Success();

        var payment = await _paymentRepository.GetByExternalIdAsync(payload.Data.Id, ct);
        if (payment is null)
            return Result.Failure("Pagamento não encontrado.");

        var nowUtc = DateTime.UtcNow;
        var correlationId = Guid.NewGuid();

        switch (payload.Data.Status?.ToLowerInvariant())
        {
            case "approved":
                payment.MarkAsApproved(nowUtc);
                
                await _unitOfWork.ExecuteAsync(async _ =>
                {
                    await _paymentRepository.UpdateAsync(payment, ct);
                }, ct);

                await _publishEndpoint.Publish(new PaymentConfirmedEvent
                {
                    PaymentId = payment.Id,
                    PaymentCode = payment.Code.Value,
                    BudgetId = payment.BudgetId,
                    BudgetCode = payment.BudgetCode,
                    OrderId = payment.OrderId,
                    OrderCode = payment.OrderCode,
                    ClientId = payment.ClientId,
                    ClientName = payment.ClientName,
                    Amount = payment.Amount.Amount,
                    PaymentMethod = payment.Method.ToString(),
                    ConfirmedAt = nowUtc,
                    CorrelationId = correlationId
                }, ct);
                break;

            case "rejected":
            case "cancelled":
                payment.MarkAsRejected(payload.Data.Status);
                
                await _unitOfWork.ExecuteAsync(async _ =>
                {
                    await _paymentRepository.UpdateAsync(payment, ct);
                }, ct);

                await _publishEndpoint.Publish(new PaymentFailedEvent
                {
                    PaymentId = payment.Id,
                    OrderId = payment.OrderId,
                    OrderCode = payment.OrderCode,
                    Reason = $"Pagamento {payload.Data.Status}",
                    FailedAt = nowUtc,
                    CorrelationId = correlationId
                }, ct);
                break;

            default:
                return Result.Success();
        }

        return Result.Success();
    }
}
