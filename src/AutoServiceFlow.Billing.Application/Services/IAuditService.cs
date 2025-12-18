namespace AutoServiceFlow.Billing.Application.Services;

public interface IAuditService
{
    Task LogAsync(
        string entityType,
        string entityId,
        string action,
        string? oldValues = null,
        string? newValues = null,
        decimal? amount = null,
        string? additionalInfo = null,
        CancellationToken ct = default);
}

