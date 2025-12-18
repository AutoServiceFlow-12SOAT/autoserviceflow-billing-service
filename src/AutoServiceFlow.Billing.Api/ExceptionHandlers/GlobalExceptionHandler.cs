using System.Net;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;

namespace AutoServiceFlow.Billing.Api.ExceptionHandlers;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (statusCode, message, errors) = exception switch
        {
            ValidationException validationEx => (
                HttpStatusCode.BadRequest,
                "Falha na validação",
                validationEx.Errors.Select(e => new { e.PropertyName, e.ErrorMessage })
            ),
            KeyNotFoundException => (
                HttpStatusCode.NotFound,
                exception.Message,
                (object?)null
            ),
            InvalidOperationException => (
                HttpStatusCode.BadRequest,
                exception.Message,
                (object?)null
            ),
            UnauthorizedAccessException => (
                HttpStatusCode.Unauthorized,
                "Acesso não autorizado.",
                (object?)null
            ),
            ArgumentException => (
                HttpStatusCode.BadRequest,
                exception.Message,
                (object?)null
            ),
            _ => (
                HttpStatusCode.InternalServerError,
                "Ocorreu um erro inesperado",
                (object?)null
            )
        };

        if (statusCode == HttpStatusCode.InternalServerError)
        {
            _logger.LogError(exception, "Exceção não tratada: {Message}", exception.Message);
        }
        else
        {
            _logger.LogWarning("Exceção tratada: {Type} - {Message}", exception.GetType().Name, exception.Message);
        }

        httpContext.Response.StatusCode = (int)statusCode;
        httpContext.Response.ContentType = "application/json";

        object response = errors is not null
            ? new { error = message, errors }
            : new { error = message };

        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

        return true;
    }
}

