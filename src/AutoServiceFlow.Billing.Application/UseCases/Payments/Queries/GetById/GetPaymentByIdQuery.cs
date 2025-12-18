using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.DTOs.PaymentDTOs;

namespace AutoServiceFlow.Billing.Application.UseCases.Payments.Queries.GetById;

public sealed record GetPaymentByIdQuery(Guid Id) : IQuery<PaymentResponseDTO>;

