namespace AutoServiceFlow.Billing.Application.Contracts.Dtos.PaymentDtos;

public sealed record PaymentListResponseDto(
    IEnumerable<PaymentListItemDto> Items,
    int Page,
    int PageSize,
    long TotalCount,
    int TotalPages);

