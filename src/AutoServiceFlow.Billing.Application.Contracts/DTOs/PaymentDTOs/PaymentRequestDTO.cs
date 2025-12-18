namespace AutoServiceFlow.Billing.Application.Contracts.DTOs.PaymentDTOs;

public sealed record PaymentRequestDTO(
    Guid BudgetId,
    string PaymentMethod);

