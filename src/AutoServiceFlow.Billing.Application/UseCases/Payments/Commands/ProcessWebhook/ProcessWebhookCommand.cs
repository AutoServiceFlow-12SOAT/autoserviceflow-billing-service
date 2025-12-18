using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.DTOs.PaymentDTOs;

namespace AutoServiceFlow.Billing.Application.UseCases.Payments.Commands.ProcessWebhook;

public sealed record ProcessWebhookCommand(WebhookPayloadDTO Payload) : ICommand;

