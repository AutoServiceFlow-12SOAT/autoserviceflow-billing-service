using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.Dtos.PaymentDtos;

namespace AutoServiceFlow.Billing.Application.UseCases.Payments.Commands.Create;

public sealed record CreatePaymentCommand(PaymentRequestDto Request) : ICommand<PaymentResponseDto>;

