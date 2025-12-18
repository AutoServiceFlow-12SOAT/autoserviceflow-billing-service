namespace AutoServiceFlow.Billing.Application.Contracts.DTOs.PaymentDTOs;

public sealed record PaymentListResponseDTO(
    IEnumerable<PaymentListItemDTO> Items,
    int Page,
    int PageSize,
    long TotalCount,
    int TotalPages);

