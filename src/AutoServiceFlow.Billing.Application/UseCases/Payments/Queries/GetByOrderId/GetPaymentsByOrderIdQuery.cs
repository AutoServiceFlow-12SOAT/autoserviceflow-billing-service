using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.DTOs.PaymentDTOs;

namespace AutoServiceFlow.Billing.Application.UseCases.Payments.Queries.GetByOrderId;

public sealed record GetPaymentsByOrderIdQuery(Guid OrderId, int Page = 1, int PageSize = 10) : IQuery<PaymentListResponseDTO>;

