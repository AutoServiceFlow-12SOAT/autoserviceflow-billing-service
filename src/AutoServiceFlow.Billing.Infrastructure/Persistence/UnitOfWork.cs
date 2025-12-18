using AutoServiceFlow.Billing.Domain.Interfaces;

namespace AutoServiceFlow.Billing.Infrastructure.Persistence;

public sealed class UnitOfWork : IUnitOfWork
{
    public async Task ExecuteAsync(Func<CancellationToken, Task> work, CancellationToken ct = default)
    {
        await work(ct);
    }

    public async Task<T> ExecuteAsync<T>(Func<CancellationToken, Task<T>> work, CancellationToken ct = default)
    {
        return await work(ct);
    }
}

