using AutoServiceFlow.Billing.Domain.Entities.AuditEntities;

namespace AutoServiceFlow.Billing.Domain.Interfaces.AuditInterfaces;

public interface IAuditRepository
{
    Task AddAsync(AuditLog auditLog, CancellationToken ct = default);
    Task<IEnumerable<AuditLog>> GetByEntityAsync(string entityType, string entityId, CancellationToken ct = default);
    Task<IEnumerable<AuditLog>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, int page, int pageSize, CancellationToken ct = default);
    Task<long> CountAsync(CancellationToken ct = default);
}

