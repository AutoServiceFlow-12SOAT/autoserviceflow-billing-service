using AutoServiceFlow.Billing.Domain.Entities.AuditEntities;
using AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;
using AutoServiceFlow.Billing.Domain.Entities.IdempotencyEntities;
using AutoServiceFlow.Billing.Domain.Entities.PaymentEntities;
using AutoServiceFlow.Billing.Infrastructure.Persistence.MongoDB.Configurations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;

namespace AutoServiceFlow.Billing.Infrastructure.Persistence.MongoDB.Context;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;
    private static bool _isConfigured = false;
    private static readonly object _lock = new();

    public MongoDbContext(string connectionString, string databaseName)
    {
        ConfigureSerializers();
        
        var client = new MongoClient(connectionString);
        _database = client.GetDatabase(databaseName);

        ConfigureIndexes();
    }

    public IMongoCollection<Budget> Budgets => _database.GetCollection<Budget>("budgets");
    public IMongoCollection<Payment> Payments => _database.GetCollection<Payment>("payments");
    public IMongoCollection<IdempotencyKey> IdempotencyKeys => _database.GetCollection<IdempotencyKey>("idempotency_keys");
    public IMongoCollection<AuditLog> AuditLogs => _database.GetCollection<AuditLog>("audit_logs");

    private static void ConfigureSerializers()
    {
        lock (_lock)
        {
            if (_isConfigured) return;

            BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
            BsonClassMaps.Register();
            
            _isConfigured = true;
        }
    }

    private void ConfigureIndexes()
    {
        var budgetIndexes = Builders<Budget>.IndexKeys;
        Budgets.Indexes.CreateMany([
            new CreateIndexModel<Budget>(budgetIndexes.Ascending(b => b.Code), new CreateIndexOptions { Unique = true }),
            new CreateIndexModel<Budget>(budgetIndexes.Ascending(b => b.OrderId), new CreateIndexOptions { Unique = true }),
            new CreateIndexModel<Budget>(budgetIndexes.Ascending(b => b.ClientId)),
            new CreateIndexModel<Budget>(budgetIndexes.Ascending(b => b.Status))
        ]);

        var paymentIndexes = Builders<Payment>.IndexKeys;
        Payments.Indexes.CreateMany([
            new CreateIndexModel<Payment>(paymentIndexes.Ascending(p => p.Code), new CreateIndexOptions { Unique = true }),
            new CreateIndexModel<Payment>(paymentIndexes.Ascending(p => p.BudgetId)),
            new CreateIndexModel<Payment>(paymentIndexes.Ascending(p => p.OrderId)),
            new CreateIndexModel<Payment>(paymentIndexes.Ascending(p => p.ExternalId)),
            new CreateIndexModel<Payment>(paymentIndexes.Ascending(p => p.Status))
        ]);

        var idempotencyIndexes = Builders<IdempotencyKey>.IndexKeys;
        IdempotencyKeys.Indexes.CreateMany([
            new CreateIndexModel<IdempotencyKey>(idempotencyIndexes.Ascending(i => i.ExpiresAt), new CreateIndexOptions { ExpireAfter = TimeSpan.Zero })
        ]);

        var auditIndexes = Builders<AuditLog>.IndexKeys;
        AuditLogs.Indexes.CreateMany([
            new CreateIndexModel<AuditLog>(auditIndexes.Combine(
                auditIndexes.Ascending(a => a.EntityType),
                auditIndexes.Ascending(a => a.EntityId))),
            new CreateIndexModel<AuditLog>(auditIndexes.Descending(a => a.CreatedAt)),
            new CreateIndexModel<AuditLog>(auditIndexes.Ascending(a => a.Action))
        ]);
    }
}
