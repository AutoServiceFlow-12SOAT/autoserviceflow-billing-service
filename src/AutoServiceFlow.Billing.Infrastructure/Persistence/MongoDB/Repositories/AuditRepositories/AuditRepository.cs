using AutoServiceFlow.Billing.Domain.Entities.AuditEntities;
using AutoServiceFlow.Billing.Domain.Interfaces.AuditInterfaces;
using AutoServiceFlow.Billing.Infrastructure.Persistence.MongoDB.Context;
using MongoDB.Driver;

namespace AutoServiceFlow.Billing.Infrastructure.Persistence.MongoDB.Repositories.AuditRepositories;

public sealed class AuditRepository : IAuditRepository
{
    private readonly MongoDbContext _context;

    public AuditRepository(MongoDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(AuditLog auditLog, CancellationToken ct = default)
    {
        await _context.AuditLogs.InsertOneAsync(auditLog, cancellationToken: ct);
    }

    public async Task<IEnumerable<AuditLog>> GetByEntityAsync(string entityType, string entityId, CancellationToken ct = default)
    {
        return await _context.AuditLogs
            .Find(a => a.EntityType == entityType && a.EntityId == entityId)
            .SortByDescending(a => a.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<AuditLog>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, int page, int pageSize, CancellationToken ct = default)
    {
        return await _context.AuditLogs
            .Find(a => a.CreatedAt >= startDate && a.CreatedAt <= endDate)
            .SortByDescending(a => a.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(ct);
    }

    public async Task<long> CountAsync(CancellationToken ct = default)
    {
        return await _context.AuditLogs.CountDocumentsAsync(_ => true, cancellationToken: ct);
    }
}

