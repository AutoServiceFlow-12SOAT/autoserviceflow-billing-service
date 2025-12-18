namespace AutoServiceFlow.Billing.Application.Contracts.DTOs.BudgetDTOs;

public sealed record BudgetRequestDTO(
    Guid OrderId,
    string OrderCode,
    Guid ClientId,
    string ClientName,
    string ClientEmail,
    Guid VehicleId,
    string VehicleDescription);

