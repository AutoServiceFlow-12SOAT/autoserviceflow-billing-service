using AutoServiceFlow.Billing.Application.Contracts.Dtos.PaymentDtos;
using AutoServiceFlow.Billing.Domain.Entities.PaymentEntities;

namespace AutoServiceFlow.Billing.Application.UseCases.Payments;

public static class PaymentMapper
{
    public static PaymentResponseDto ToResponse(Payment payment) => new(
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

