using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.Dtos.PaymentDtos;

namespace AutoServiceFlow.Billing.Application.UseCases.Payments.Queries.List;

public sealed record ListPaymentsQuery(int Page = 1, int PageSize = 10) : IQuery<PaymentListResponseDto>;

