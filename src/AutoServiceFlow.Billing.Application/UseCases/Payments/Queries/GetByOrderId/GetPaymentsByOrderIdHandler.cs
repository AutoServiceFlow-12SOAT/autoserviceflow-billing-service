using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.DTOs.PaymentDTOs;
using AutoServiceFlow.Billing.Domain.Interfaces.PaymentInterfaces;
using MediatR;

namespace AutoServiceFlow.Billing.Application.UseCases.Payments.Queries.GetByOrderId;

public sealed class GetPaymentsByOrderIdHandler : IRequestHandler<GetPaymentsByOrderIdQuery, PaymentListResponseDTO>
{
    private readonly IPaymentRepository _paymentRepository;

    public GetPaymentsByOrderIdHandler(IPaymentRepository paymentRepository)
    {
        _paymentRepository = paymentRepository;
    }

    public async Task<PaymentListResponseDTO> Handle(GetPaymentsByOrderIdQuery query, CancellationToken ct)
    {
        var items = await _paymentRepository.GetByOrderIdAsync(query.OrderId, query.Page, query.PageSize, ct);
        var totalCount = await _paymentRepository.CountAsync(ct);
        var totalPages = (int)Math.Ceiling((double)totalCount / query.PageSize);

        return new PaymentListResponseDTO(
            items.Select(p => new PaymentListItemDTO(
                p.Id,
                p.Code,
                p.OrderCode,
                p.ClientName,
                p.Amount,
                p.Status.ToString(),
                p.Method.ToString(),
                p.CreatedAt,
                p.CompletedAt)),
            query.Page,
            query.PageSize,
            totalCount,
            totalPages);
    }
}

