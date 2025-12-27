namespace AutoServiceFlow.Billing.Application.Contracts.Dtos.BudgetDtos;

public sealed record BudgetRequestDto(
    Guid OrderId,
    string OrderCode,
    Guid ClientId,
    string ClientName,
    string ClientEmail,
    Guid VehicleId,
    string VehicleDescription);

