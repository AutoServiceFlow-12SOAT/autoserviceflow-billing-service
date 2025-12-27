using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.Dtos.PaymentDtos;

namespace AutoServiceFlow.Billing.Application.UseCases.Payments.Queries.GetById;

public sealed record GetPaymentByIdQuery(Guid Id) : IQuery<PaymentResponseDto>;

