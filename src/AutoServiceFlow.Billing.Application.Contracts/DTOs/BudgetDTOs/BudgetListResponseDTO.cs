namespace AutoServiceFlow.Billing.Application.Contracts.DTOs.BudgetDTOs;

public sealed record BudgetListResponseDTO(
    IEnumerable<BudgetListItemDTO> Items,
    int Page,
    int PageSize,
    long TotalCount,
    int TotalPages);

