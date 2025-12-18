using AutoServiceFlow.Billing.Domain.Entities.PaymentEntities;
using AutoServiceFlow.Billing.Domain.Enums;
using AutoServiceFlow.Billing.Domain.Interfaces.PaymentInterfaces;
using AutoServiceFlow.Billing.Domain.Projections.PaymentProjections;
using AutoServiceFlow.Billing.Infrastructure.Persistence.MongoDB.Context;
using MongoDB.Driver;

namespace AutoServiceFlow.Billing.Infrastructure.Persistence.MongoDB.Repositories.PaymentRepositories;

public sealed class PaymentRepository : IPaymentRepository
{
    private readonly MongoDbContext _context;

    public PaymentRepository(MongoDbContext context)
    {
        _context = context;
    }

    public async Task<Payment?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Payments
            .Find(p => p.Id == id)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<Payment?> GetByCodeAsync(string code, CancellationToken ct = default)
    {
        return await _context.Payments
            .Find(p => p.Code == code)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<Payment?> GetByExternalIdAsync(string externalId, CancellationToken ct = default)
    {
        return await _context.Payments
            .Find(p => p.ExternalId != null && p.ExternalId.Value == externalId)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<Payment?> GetByBudgetIdAsync(Guid budgetId, CancellationToken ct = default)
    {
        return await _context.Payments
            .Find(p => p.BudgetId == budgetId)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<IEnumerable<PaymentListItemSnapshot>> GetAllAsync(int page, int pageSize, CancellationToken ct = default)
    {
        var payments = await _context.Payments
            .Find(_ => true)
            .SortByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(ct);

        return payments.Select(p => new PaymentListItemSnapshot(
            p.Id,
            p.Code.Value,
            p.OrderCode,
            p.ClientName,
            p.Amount.Amount,
            p.Status,
            p.Method,
            p.CreatedAt,
            p.CompletedAt));
    }

    public async Task<IEnumerable<PaymentListItemSnapshot>> GetByStatusAsync(PaymentStatus status, int page, int pageSize, CancellationToken ct = default)
    {
        var payments = await _context.Payments
            .Find(p => p.Status == status)
            .SortByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(ct);

        return payments.Select(p => new PaymentListItemSnapshot(
            p.Id,
            p.Code.Value,
            p.OrderCode,
            p.ClientName,
            p.Amount.Amount,
            p.Status,
            p.Method,
            p.CreatedAt,
            p.CompletedAt));
    }

    public async Task<IEnumerable<PaymentListItemSnapshot>> GetByOrderIdAsync(Guid orderId, int page, int pageSize, CancellationToken ct = default)
    {
        var payments = await _context.Payments
            .Find(p => p.OrderId == orderId)
            .SortByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(ct);

        return payments.Select(p => new PaymentListItemSnapshot(
            p.Id,
            p.Code.Value,
            p.OrderCode,
            p.ClientName,
            p.Amount.Amount,
            p.Status,
            p.Method,
            p.CreatedAt,
            p.CompletedAt));
    }

    public async Task<long> CountAsync(CancellationToken ct = default)
    {
        return await _context.Payments.CountDocumentsAsync(_ => true, cancellationToken: ct);
    }

    public async Task AddAsync(Payment payment, CancellationToken ct = default)
    {
        await _context.Payments.InsertOneAsync(payment, cancellationToken: ct);
    }

    public async Task UpdateAsync(Payment payment, CancellationToken ct = default)
    {
        await _context.Payments.ReplaceOneAsync(p => p.Id == payment.Id, payment, cancellationToken: ct);
    }
}

