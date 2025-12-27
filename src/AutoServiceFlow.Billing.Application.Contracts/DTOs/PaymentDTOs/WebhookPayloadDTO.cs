namespace AutoServiceFlow.Billing.Application.Contracts.Dtos.PaymentDtos;

public sealed record WebhookPayloadDto(
    string Action,
    string Type,
    WebhookDataDto Data);

public sealed record WebhookDataDto(
    string Id,
    string? Status);

