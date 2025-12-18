namespace AutoServiceFlow.Billing.Domain.Entities.IdempotencyEntities;

public sealed class IdempotencyKey
{
    public string Key { get; private set; }
    public string RequestHash { get; private set; }
    public string? ResponseBody { get; private set; }
    public int StatusCode { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime ExpiresAt { get; private set; }

    private IdempotencyKey()
    {
        Key = string.Empty;
        RequestHash = string.Empty;
    }

    private IdempotencyKey(string key, string requestHash, DateTime createdAt)
    {
        Key = key;
        RequestHash = requestHash;
        CreatedAt = createdAt;
        ExpiresAt = createdAt.AddHours(24);
    }

    public static IdempotencyKey Create(string key, string requestHash)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Chave de idempotência não pode ser vazia.", nameof(key));

        if (key.Length > 64)
            throw new ArgumentException("Chave de idempotência não pode ter mais de 64 caracteres.", nameof(key));

        return new IdempotencyKey(key, requestHash, DateTime.UtcNow);
    }

    public void SetResponse(string responseBody, int statusCode)
    {
        ResponseBody = responseBody;
        StatusCode = statusCode;
    }

    public bool IsExpired() => DateTime.UtcNow > ExpiresAt;

    public bool HasResponse() => ResponseBody is not null;
}

