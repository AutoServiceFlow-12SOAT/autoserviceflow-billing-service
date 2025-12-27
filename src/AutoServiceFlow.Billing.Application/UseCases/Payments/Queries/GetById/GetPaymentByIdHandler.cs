using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.Dtos.PaymentDtos;
using AutoServiceFlow.Billing.Domain.Entities.PaymentEntities;
using AutoServiceFlow.Billing.Domain.Interfaces.PaymentInterfaces;
using MediatR;

namespace AutoServiceFlow.Billing.Application.UseCases.Payments.Queries.GetById;

public sealed class GetPaymentByIdHandler : IRequestHandler<GetPaymentByIdQuery, PaymentResponseDto>
{
    private readonly IPaymentRepository _paymentRepository;

    public GetPaymentByIdHandler(IPaymentRepository paymentRepository)
    {
        _paymentRepository = paymentRepository;
    }

    public async Task<PaymentResponseDto> Handle(GetPaymentByIdQuery query, CancellationToken ct)
    {
        var payment = await _paymentRepository.GetByIdAsync(query.Id, ct)
            ?? throw new KeyNotFoundException("Pagamento não encontrado.");

        return MapToResponse(payment);
    }

    private static PaymentResponseDto MapToResponse(Payment payment) => new(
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

