using AutoServiceFlow.Billing.Domain.Entities.IdempotencyEntities;

namespace AutoServiceFlow.Billing.Domain.Interfaces.IdempotencyInterfaces;

public interface IIdempotencyRepository
{
    Task<IdempotencyKey?> GetByKeyAsync(string key, CancellationToken ct = default);
    Task AddAsync(IdempotencyKey idempotencyKey, CancellationToken ct = default);
    Task UpdateAsync(IdempotencyKey idempotencyKey, CancellationToken ct = default);
    Task DeleteExpiredAsync(CancellationToken ct = default);
}

