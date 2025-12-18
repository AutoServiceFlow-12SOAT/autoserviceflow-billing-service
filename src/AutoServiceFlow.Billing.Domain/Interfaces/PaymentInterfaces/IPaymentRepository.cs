using AutoServiceFlow.Billing.Domain.Entities.PaymentEntities;
using AutoServiceFlow.Billing.Domain.Enums;
using AutoServiceFlow.Billing.Domain.Projections.PaymentProjections;

namespace AutoServiceFlow.Billing.Domain.Interfaces.PaymentInterfaces;

public interface IPaymentRepository
{
    Task<Payment?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Payment?> GetByCodeAsync(string code, CancellationToken ct = default);
    Task<Payment?> GetByExternalIdAsync(string externalId, CancellationToken ct = default);
    Task<Payment?> GetByBudgetIdAsync(Guid budgetId, CancellationToken ct = default);
    Task<IEnumerable<PaymentListItemSnapshot>> GetAllAsync(int page, int pageSize, CancellationToken ct = default);
    Task<IEnumerable<PaymentListItemSnapshot>> GetByStatusAsync(PaymentStatus status, int page, int pageSize, CancellationToken ct = default);
    Task<IEnumerable<PaymentListItemSnapshot>> GetByOrderIdAsync(Guid orderId, int page, int pageSize, CancellationToken ct = default);
    Task<long> CountAsync(CancellationToken ct = default);
    Task AddAsync(Payment payment, CancellationToken ct = default);
    Task UpdateAsync(Payment payment, CancellationToken ct = default);
}

