using AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;
using AutoServiceFlow.Billing.Domain.Enums;
using AutoServiceFlow.Billing.Domain.Projections.BudgetProjections;

namespace AutoServiceFlow.Billing.Domain.Interfaces.BudgetInterfaces;

public interface IBudgetRepository
{
    Task<Budget?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Budget?> GetByCodeAsync(string code, CancellationToken ct = default);
    Task<Budget?> GetByOrderIdAsync(Guid orderId, CancellationToken ct = default);
    Task<IEnumerable<BudgetListItemSnapshot>> GetAllAsync(int page, int pageSize, CancellationToken ct = default);
    Task<IEnumerable<BudgetListItemSnapshot>> GetByStatusAsync(BudgetStatus status, int page, int pageSize, CancellationToken ct = default);
    Task<IEnumerable<BudgetListItemSnapshot>> GetByClientIdAsync(Guid clientId, int page, int pageSize, CancellationToken ct = default);
    Task<long> CountAsync(CancellationToken ct = default);
    Task<long> CountByStatusAsync(BudgetStatus status, CancellationToken ct = default);
    Task AddAsync(Budget budget, CancellationToken ct = default);
    Task UpdateAsync(Budget budget, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}

