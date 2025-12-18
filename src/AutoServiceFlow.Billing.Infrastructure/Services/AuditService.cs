using AutoServiceFlow.Billing.Application.Services;
using AutoServiceFlow.Billing.Domain.Entities.AuditEntities;
using AutoServiceFlow.Billing.Domain.Interfaces.AuditInterfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace AutoServiceFlow.Billing.Infrastructure.Services;

public sealed class AuditService : IAuditService
{
    private readonly IAuditRepository _auditRepository;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<AuditService> _logger;

    public AuditService(
        IAuditRepository auditRepository,
        IHttpContextAccessor httpContextAccessor,
        ILogger<AuditService> logger)
    {
        _auditRepository = auditRepository;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public async Task LogAsync(
        string entityType,
        string entityId,
        string action,
        string? oldValues = null,
        string? newValues = null,
        decimal? amount = null,
        string? additionalInfo = null,
        CancellationToken ct = default)
    {
        try
        {
            var context = _httpContextAccessor.HttpContext;
            
            var userId = context?.User?.FindFirst("sub")?.Value 
                ?? context?.User?.FindFirst("user_id")?.Value;
            var userName = context?.User?.FindFirst("name")?.Value 
                ?? context?.User?.FindFirst("email")?.Value;
            var ipAddress = GetClientIpAddress(context);
            var userAgent = context?.Request.Headers["User-Agent"].FirstOrDefault();

            var auditLog = AuditLog.Create(
                entityType,
                entityId,
                action,
                userId,
                userName,
                ipAddress,
                userAgent,
                oldValues,
                newValues,
                amount,
                additionalInfo);

            await _auditRepository.AddAsync(auditLog, ct);

            _logger.LogInformation(
                "Audit: {Action} on {EntityType}/{EntityId} by {UserId} from {IpAddress}",
                action, entityType, entityId, userId ?? "anonymous", ipAddress ?? "unknown");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Falha ao registrar auditoria para {EntityType}/{EntityId}", entityType, entityId);
        }
    }

    private static string? GetClientIpAddress(HttpContext? context)
    {
        if (context is null) return null;

        var forwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrEmpty(forwardedFor))
        {
            return forwardedFor.Split(',').First().Trim();
        }

        return context.Connection.RemoteIpAddress?.ToString();
    }
}

