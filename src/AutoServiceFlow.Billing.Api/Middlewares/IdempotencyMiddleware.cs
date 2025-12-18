using System.Security.Cryptography;
using System.Text;
using AutoServiceFlow.Billing.Domain.Entities.IdempotencyEntities;
using AutoServiceFlow.Billing.Domain.Interfaces.IdempotencyInterfaces;

namespace AutoServiceFlow.Billing.Api.Middlewares;

public class IdempotencyMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<IdempotencyMiddleware> _logger;
    private static readonly HashSet<string> _idempotentPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        "/api/budgets",
        "/api/payments"
    };

    public IdempotencyMiddleware(RequestDelegate next, ILogger<IdempotencyMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, IIdempotencyRepository idempotencyRepository)
    {
        if (!ShouldApplyIdempotency(context))
        {
            await _next(context);
            return;
        }

        var idempotencyKey = context.Request.Headers["X-Idempotency-Key"].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(new { error = "Header X-Idempotency-Key é obrigatório para esta operação." });
            return;
        }

        context.Request.EnableBuffering();
        var requestBody = await ReadRequestBodyAsync(context.Request);
        var requestHash = ComputeHash(requestBody);

        var existingKey = await idempotencyRepository.GetByKeyAsync(idempotencyKey);

        if (existingKey is not null)
        {
            if (existingKey.IsExpired())
            {
                _logger.LogWarning("Chave de idempotência expirada: {Key}", idempotencyKey);
            }
            else if (existingKey.RequestHash != requestHash)
            {
                _logger.LogWarning("Conflito de idempotência: chave {Key} usada com corpo diferente", idempotencyKey);
                context.Response.StatusCode = StatusCodes.Status409Conflict;
                await context.Response.WriteAsJsonAsync(new { error = "Chave de idempotência já utilizada com dados diferentes." });
                return;
            }
            else if (existingKey.HasResponse())
            {
                _logger.LogInformation("Retornando resposta em cache para chave: {Key}", idempotencyKey);
                context.Response.StatusCode = existingKey.StatusCode;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(existingKey.ResponseBody!);
                return;
            }
        }

        var newKey = IdempotencyKey.Create(idempotencyKey, requestHash);
        
        if (existingKey is null)
        {
            await idempotencyRepository.AddAsync(newKey);
        }

        var originalBodyStream = context.Response.Body;
        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        await _next(context);

        responseBody.Seek(0, SeekOrigin.Begin);
        var responseText = await new StreamReader(responseBody).ReadToEndAsync();
        responseBody.Seek(0, SeekOrigin.Begin);

        newKey.SetResponse(responseText, context.Response.StatusCode);
        await idempotencyRepository.UpdateAsync(newKey);

        await responseBody.CopyToAsync(originalBodyStream);
        context.Response.Body = originalBodyStream;
    }

    private bool ShouldApplyIdempotency(HttpContext context)
    {
        if (context.Request.Method != HttpMethods.Post)
            return false;

        var path = context.Request.Path.Value ?? string.Empty;
        
        foreach (var idempotentPath in _idempotentPaths)
        {
            if (path.Equals(idempotentPath, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        if (path.Contains("/approve", StringComparison.OrdinalIgnoreCase) ||
            path.Contains("/reject", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return false;
    }

    private static async Task<string> ReadRequestBodyAsync(HttpRequest request)
    {
        request.Body.Position = 0;
        using var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true);
        var body = await reader.ReadToEndAsync();
        request.Body.Position = 0;
        return body;
    }

    private static string ComputeHash(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToBase64String(bytes);
    }
}

public static class IdempotencyMiddlewareExtensions
{
    public static IApplicationBuilder UseIdempotency(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<IdempotencyMiddleware>();
    }
}

