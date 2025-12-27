namespace AutoServiceFlow.Billing.Application.Contracts.Dtos.PaymentDtos;

public sealed record PaymentRequestDto(
    Guid BudgetId,
    string PaymentMethod);

