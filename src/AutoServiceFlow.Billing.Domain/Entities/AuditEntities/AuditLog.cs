namespace AutoServiceFlow.Billing.Domain.Entities.AuditEntities;

public sealed class AuditLog
{
    public Guid Id { get; private set; }
    public string EntityType { get; private set; }
    public string EntityId { get; private set; }
    public string Action { get; private set; }
    public string? UserId { get; private set; }
    public string? UserName { get; private set; }
    public string? IpAddress { get; private set; }
    public string? UserAgent { get; private set; }
    public string? OldValues { get; private set; }
    public string? NewValues { get; private set; }
    public decimal? Amount { get; private set; }
    public string? AdditionalInfo { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private AuditLog()
    {
        EntityType = string.Empty;
        EntityId = string.Empty;
        Action = string.Empty;
    }

    private AuditLog(
        string entityType,
        string entityId,
        string action,
        string? userId,
        string? userName,
        string? ipAddress,
        string? userAgent,
        string? oldValues,
        string? newValues,
        decimal? amount,
        string? additionalInfo)
    {
        Id = Guid.NewGuid();
        EntityType = entityType;
        EntityId = entityId;
        Action = action;
        UserId = userId;
        UserName = userName;
        IpAddress = ipAddress;
        UserAgent = userAgent;
        OldValues = oldValues;
        NewValues = newValues;
        Amount = amount;
        AdditionalInfo = additionalInfo;
        CreatedAt = DateTime.UtcNow;
    }

    public static AuditLog Create(
        string entityType,
        string entityId,
        string action,
        string? userId = null,
        string? userName = null,
        string? ipAddress = null,
        string? userAgent = null,
        string? oldValues = null,
        string? newValues = null,
        decimal? amount = null,
        string? additionalInfo = null)
    {
        if (string.IsNullOrWhiteSpace(entityType))
            throw new ArgumentException("Tipo de entidade não pode ser vazio.", nameof(entityType));

        if (string.IsNullOrWhiteSpace(entityId))
            throw new ArgumentException("ID da entidade não pode ser vazio.", nameof(entityId));

        if (string.IsNullOrWhiteSpace(action))
            throw new ArgumentException("Ação não pode ser vazia.", nameof(action));

        return new AuditLog(
            entityType, entityId, action,
            userId, userName, ipAddress, userAgent,
            oldValues, newValues, amount, additionalInfo);
    }
}

public static class AuditActions
{
    public const string BudgetCreated = "BUDGET_CREATED";
    public const string BudgetApproved = "BUDGET_APPROVED";
    public const string BudgetRejected = "BUDGET_REJECTED";
    public const string BudgetItemAdded = "BUDGET_ITEM_ADDED";
    public const string PaymentCreated = "PAYMENT_CREATED";
    public const string PaymentApproved = "PAYMENT_APPROVED";
    public const string PaymentRejected = "PAYMENT_REJECTED";
    public const string PaymentRefunded = "PAYMENT_REFUNDED";
    public const string WebhookReceived = "WEBHOOK_RECEIVED";
    public const string WebhookProcessed = "WEBHOOK_PROCESSED";
}

