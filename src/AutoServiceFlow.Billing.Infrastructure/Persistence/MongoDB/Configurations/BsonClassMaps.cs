using AutoServiceFlow.Billing.Domain.Entities.AuditEntities;
using AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;
using AutoServiceFlow.Billing.Domain.Entities.IdempotencyEntities;
using AutoServiceFlow.Billing.Domain.Entities.PaymentEntities;
using AutoServiceFlow.Billing.Domain.ValueObjects.Budgets;
using AutoServiceFlow.Billing.Domain.ValueObjects.Common;
using AutoServiceFlow.Billing.Domain.ValueObjects.Payments;
using MongoDB.Bson.Serialization;

namespace AutoServiceFlow.Billing.Infrastructure.Persistence.MongoDB.Configurations;

public static class BsonClassMaps
{
    private static bool _isRegistered = false;
    private static readonly object _lock = new();

    public static void Register()
    {
        lock (_lock)
        {
            if (_isRegistered) return;

            RegisterValueObjects();
            RegisterEntities();

            _isRegistered = true;
        }
    }

    private static void RegisterValueObjects()
    {
        BsonClassMap.RegisterClassMap<Money>(cm =>
        {
            cm.AutoMap();
            cm.MapMember(m => m.Amount);
            cm.MapCreator(m => Money.From(m.Amount));
        });

        BsonClassMap.RegisterClassMap<BudgetCode>(cm =>
        {
            cm.AutoMap();
            cm.MapMember(m => m.Value);
            cm.MapCreator(m => BudgetCode.Create(m.Value));
        });

        BsonClassMap.RegisterClassMap<PaymentCode>(cm =>
        {
            cm.AutoMap();
            cm.MapMember(m => m.Value);
            cm.MapCreator(m => PaymentCode.Create(m.Value));
        });

        BsonClassMap.RegisterClassMap<ExternalPaymentId>(cm =>
        {
            cm.AutoMap();
            cm.MapMember(m => m.Value);
            cm.MapCreator(m => ExternalPaymentId.Create(m.Value));
        });
    }

    private static void RegisterEntities()
    {
        BsonClassMap.RegisterClassMap<Budget>(cm =>
        {
            cm.AutoMap();
            cm.MapIdMember(b => b.Id);
            cm.MapMember(b => b.Code);
            cm.MapMember(b => b.OrderId);
            cm.MapMember(b => b.OrderCode);
            cm.MapMember(b => b.ClientId);
            cm.MapMember(b => b.ClientName);
            cm.MapMember(b => b.ClientEmail);
            cm.MapMember(b => b.VehicleId);
            cm.MapMember(b => b.VehicleDescription);
            cm.MapMember(b => b.Status);
            cm.MapMember(b => b.TotalAmount);
            cm.MapMember(b => b.Notes);
            cm.MapMember(b => b.CreatedAt);
            cm.MapMember(b => b.ApprovedAt);
            cm.MapMember(b => b.RejectedAt);
            cm.MapMember(b => b.ExpiresAt);
            cm.MapMember(b => b.Items);
            cm.SetIgnoreExtraElements(true);
        });

        BsonClassMap.RegisterClassMap<BudgetItem>(cm =>
        {
            cm.AutoMap();
            cm.MapIdMember(bi => bi.Id);
            cm.MapMember(bi => bi.Type);
            cm.MapMember(bi => bi.Name);
            cm.MapMember(bi => bi.Description);
            cm.MapMember(bi => bi.Quantity);
            cm.MapMember(bi => bi.UnitPrice);
            cm.MapMember(bi => bi.TotalPrice);
            cm.SetIgnoreExtraElements(true);
        });

        BsonClassMap.RegisterClassMap<Payment>(cm =>
        {
            cm.AutoMap();
            cm.MapIdMember(p => p.Id);
            cm.MapMember(p => p.Code);
            cm.MapMember(p => p.BudgetId);
            cm.MapMember(p => p.BudgetCode);
            cm.MapMember(p => p.OrderId);
            cm.MapMember(p => p.OrderCode);
            cm.MapMember(p => p.ClientId);
            cm.MapMember(p => p.ClientName);
            cm.MapMember(p => p.Amount);
            cm.MapMember(p => p.Method);
            cm.MapMember(p => p.Status);
            cm.MapMember(p => p.ExternalId);
            cm.MapMember(p => p.ExternalUrl);
            cm.MapMember(p => p.FailureReason);
            cm.MapMember(p => p.CreatedAt);
            cm.MapMember(p => p.ProcessedAt);
            cm.MapMember(p => p.CompletedAt);
            cm.SetIgnoreExtraElements(true);
        });

        BsonClassMap.RegisterClassMap<IdempotencyKey>(cm =>
        {
            cm.AutoMap();
            cm.MapIdMember(i => i.Key);
            cm.MapMember(i => i.RequestHash);
            cm.MapMember(i => i.ResponseBody);
            cm.MapMember(i => i.StatusCode);
            cm.MapMember(i => i.CreatedAt);
            cm.MapMember(i => i.ExpiresAt);
            cm.SetIgnoreExtraElements(true);
        });

        BsonClassMap.RegisterClassMap<AuditLog>(cm =>
        {
            cm.AutoMap();
            cm.MapIdMember(a => a.Id);
            cm.MapMember(a => a.EntityType);
            cm.MapMember(a => a.EntityId);
            cm.MapMember(a => a.Action);
            cm.MapMember(a => a.UserId);
            cm.MapMember(a => a.UserName);
            cm.MapMember(a => a.IpAddress);
            cm.MapMember(a => a.UserAgent);
            cm.MapMember(a => a.OldValues);
            cm.MapMember(a => a.NewValues);
            cm.MapMember(a => a.Amount);
            cm.MapMember(a => a.AdditionalInfo);
            cm.MapMember(a => a.CreatedAt);
            cm.SetIgnoreExtraElements(true);
        });
    }
}
