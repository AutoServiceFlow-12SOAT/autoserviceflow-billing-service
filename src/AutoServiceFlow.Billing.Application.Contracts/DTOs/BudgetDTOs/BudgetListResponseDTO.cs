namespace AutoServiceFlow.Billing.Application.Contracts.Dtos.BudgetDtos;

public sealed record BudgetListResponseDto(
    IEnumerable<BudgetListItemDto> Items,
    int Page,
    int PageSize,
    long TotalCount,
    int TotalPages);

