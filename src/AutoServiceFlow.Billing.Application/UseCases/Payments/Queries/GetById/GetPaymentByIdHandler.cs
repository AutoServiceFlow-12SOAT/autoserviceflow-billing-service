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

        return PaymentMapper.ToResponse(payment);
    }
}

