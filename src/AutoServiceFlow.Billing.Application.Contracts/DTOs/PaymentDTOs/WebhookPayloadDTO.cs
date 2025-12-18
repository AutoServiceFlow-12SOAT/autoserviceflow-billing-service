namespace AutoServiceFlow.Billing.Application.Contracts.DTOs.PaymentDTOs;

public sealed record WebhookPayloadDTO(
    string Action,
    string Type,
    WebhookDataDTO Data);

public sealed record WebhookDataDTO(
    string Id,
    string? Status);

