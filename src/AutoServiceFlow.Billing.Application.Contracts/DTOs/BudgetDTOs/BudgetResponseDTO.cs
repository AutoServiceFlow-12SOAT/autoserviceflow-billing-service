namespace AutoServiceFlow.Billing.Application.Contracts.DTOs.BudgetDTOs;

public sealed record BudgetResponseDTO(
    Guid Id,
    string Code,
    Guid OrderId,
    string OrderCode,
    Guid ClientId,
    string ClientName,
    string ClientEmail,
    Guid VehicleId,
    string VehicleDescription,
    string Status,
    decimal TotalAmount,
    string Notes,
    DateTime CreatedAt,
    DateTime? ApprovedAt,
    DateTime? RejectedAt,
    DateTime ExpiresAt,
    IEnumerable<BudgetItemDTO> Items);

