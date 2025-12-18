using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.DTOs.PaymentDTOs;

namespace AutoServiceFlow.Billing.Application.UseCases.Payments.Commands.Create;

public sealed record CreatePaymentCommand(PaymentRequestDTO Request) : ICommand<PaymentResponseDTO>;

