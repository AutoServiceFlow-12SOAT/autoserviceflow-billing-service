using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.Dtos.PaymentDtos;

namespace AutoServiceFlow.Billing.Application.UseCases.Payments.Commands.ProcessWebhook;

public sealed record ProcessWebhookCommand(WebhookPayloadDto Payload) : ICommand;

