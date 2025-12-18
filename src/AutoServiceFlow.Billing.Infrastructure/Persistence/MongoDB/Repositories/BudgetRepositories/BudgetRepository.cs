using AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;
using AutoServiceFlow.Billing.Domain.Enums;
using AutoServiceFlow.Billing.Domain.Interfaces.BudgetInterfaces;
using AutoServiceFlow.Billing.Domain.Projections.BudgetProjections;
using AutoServiceFlow.Billing.Infrastructure.Persistence.MongoDB.Context;
using MongoDB.Driver;

namespace AutoServiceFlow.Billing.Infrastructure.Persistence.MongoDB.Repositories.BudgetRepositories;

public sealed class BudgetRepository : IBudgetRepository
{
    private readonly MongoDbContext _context;

    public BudgetRepository(MongoDbContext context)
    {
        _context = context;
    }

    public async Task<Budget?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Budgets
            .Find(b => b.Id == id)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<Budget?> GetByCodeAsync(string code, CancellationToken ct = default)
    {
        return await _context.Budgets
            .Find(b => b.Code.Value == code)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<Budget?> GetByOrderIdAsync(Guid orderId, CancellationToken ct = default)
    {
        return await _context.Budgets
            .Find(b => b.OrderId == orderId)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<IEnumerable<BudgetListItemSnapshot>> GetAllAsync(int page, int pageSize, CancellationToken ct = default)
    {
        var budgets = await _context.Budgets
            .Find(_ => true)
            .SortByDescending(b => b.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(ct);

        return budgets.Select(b => new BudgetListItemSnapshot(
            b.Id,
            b.Code.Value,
            b.OrderCode,
            b.ClientName,
            b.VehicleDescription,
            b.Status,
            b.TotalAmount.Amount,
            b.CreatedAt,
            b.ExpiresAt));
    }

    public async Task<IEnumerable<BudgetListItemSnapshot>> GetByStatusAsync(BudgetStatus status, int page, int pageSize, CancellationToken ct = default)
    {
        var budgets = await _context.Budgets
            .Find(b => b.Status == status)
            .SortByDescending(b => b.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(ct);

        return budgets.Select(b => new BudgetListItemSnapshot(
            b.Id,
            b.Code.Value,
            b.OrderCode,
            b.ClientName,
            b.VehicleDescription,
            b.Status,
            b.TotalAmount.Amount,
            b.CreatedAt,
            b.ExpiresAt));
    }

    public async Task<IEnumerable<BudgetListItemSnapshot>> GetByClientIdAsync(Guid clientId, int page, int pageSize, CancellationToken ct = default)
    {
        var budgets = await _context.Budgets
            .Find(b => b.ClientId == clientId)
            .SortByDescending(b => b.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(ct);

        return budgets.Select(b => new BudgetListItemSnapshot(
            b.Id,
            b.Code.Value,
            b.OrderCode,
            b.ClientName,
            b.VehicleDescription,
            b.Status,
            b.TotalAmount.Amount,
            b.CreatedAt,
            b.ExpiresAt));
    }

    public async Task<long> CountAsync(CancellationToken ct = default)
    {
        return await _context.Budgets.CountDocumentsAsync(_ => true, cancellationToken: ct);
    }

    public async Task<long> CountByStatusAsync(BudgetStatus status, CancellationToken ct = default)
    {
        return await _context.Budgets.CountDocumentsAsync(b => b.Status == status, cancellationToken: ct);
    }

    public async Task AddAsync(Budget budget, CancellationToken ct = default)
    {
        await _context.Budgets.InsertOneAsync(budget, cancellationToken: ct);
    }

    public async Task UpdateAsync(Budget budget, CancellationToken ct = default)
    {
        await _context.Budgets.ReplaceOneAsync(b => b.Id == budget.Id, budget, cancellationToken: ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        await _context.Budgets.DeleteOneAsync(b => b.Id == id, ct);
    }
}

