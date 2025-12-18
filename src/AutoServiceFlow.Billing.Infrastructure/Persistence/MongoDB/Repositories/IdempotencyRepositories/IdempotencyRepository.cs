using AutoServiceFlow.Billing.Domain.Entities.IdempotencyEntities;
using AutoServiceFlow.Billing.Domain.Interfaces.IdempotencyInterfaces;
using AutoServiceFlow.Billing.Infrastructure.Persistence.MongoDB.Context;
using MongoDB.Driver;

namespace AutoServiceFlow.Billing.Infrastructure.Persistence.MongoDB.Repositories.IdempotencyRepositories;

public sealed class IdempotencyRepository : IIdempotencyRepository
{
    private readonly MongoDbContext _context;

    public IdempotencyRepository(MongoDbContext context)
    {
        _context = context;
    }

    public async Task<IdempotencyKey?> GetByKeyAsync(string key, CancellationToken ct = default)
    {
        return await _context.IdempotencyKeys
            .Find(i => i.Key == key)
            .FirstOrDefaultAsync(ct);
    }

    public async Task AddAsync(IdempotencyKey idempotencyKey, CancellationToken ct = default)
    {
        await _context.IdempotencyKeys.InsertOneAsync(idempotencyKey, cancellationToken: ct);
    }

    public async Task UpdateAsync(IdempotencyKey idempotencyKey, CancellationToken ct = default)
    {
        await _context.IdempotencyKeys.ReplaceOneAsync(
            i => i.Key == idempotencyKey.Key,
            idempotencyKey,
            cancellationToken: ct);
    }

    public async Task DeleteExpiredAsync(CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        await _context.IdempotencyKeys.DeleteManyAsync(i => i.ExpiresAt < now, ct);
    }
}

