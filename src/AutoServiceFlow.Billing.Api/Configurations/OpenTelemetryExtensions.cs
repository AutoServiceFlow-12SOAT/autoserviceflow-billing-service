using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace AutoServiceFlow.Billing.Api.Configurations;

public static class OpenTelemetryExtensions
{
    public static IServiceCollection AddOpenTelemetryObservability(
        this IServiceCollection services,
        IConfiguration configuration,
        string serviceName = "billing-service")
    {
        var resourceBuilder = ResourceBuilder.CreateDefault()
            .AddService(serviceName: serviceName, serviceVersion: "1.0.0")
            .AddAttributes(new Dictionary<string, object>
            {
                ["deployment.environment"] = configuration["ASPNETCORE_ENVIRONMENT"] ?? "Development",
                ["service.namespace"] = "autoserviceflow"
            });

        services.AddOpenTelemetry()
            .WithTracing(tracing =>
            {
                tracing
                    .SetResourceBuilder(resourceBuilder)
                    .AddAspNetCoreInstrumentation(options =>
                    {
                        options.RecordException = true;
                        options.Filter = httpContext => 
                            !httpContext.Request.Path.StartsWithSegments("/health") &&
                            !httpContext.Request.Path.StartsWithSegments("/metrics");
                    })
                    .AddHttpClientInstrumentation(options =>
                    {
                        options.RecordException = true;
                    });

                ConfigureTracingExporter(tracing, configuration);
            })
            .WithMetrics(metrics =>
            {
                metrics
                    .SetResourceBuilder(resourceBuilder)
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddRuntimeInstrumentation()
                    .AddProcessInstrumentation();

                ConfigureMetricsExporter(metrics, configuration);
            });

        return services;
    }

    private static void ConfigureTracingExporter(TracerProviderBuilder tracing, IConfiguration configuration)
    {
        var exporterType = configuration["OpenTelemetry:Exporter"]?.ToLowerInvariant() ?? "console";
        var newRelicLicenseKey = configuration["NEW_RELIC_LICENSE_KEY"] ?? 
                                  configuration["OpenTelemetry:NewRelic:LicenseKey"];

        if (!string.IsNullOrEmpty(newRelicLicenseKey))
        {
            tracing.AddOtlpExporter(options =>
            {
                options.Endpoint = new Uri("https://otlp.nr-data.net:4317");
                options.Headers = $"api-key={newRelicLicenseKey}";
            });
            return;
        }

        switch (exporterType)
        {
            case "otlp":
                var otlpEndpoint = configuration["OpenTelemetry:OtlpEndpoint"] ?? "http://localhost:4317";
                tracing.AddOtlpExporter(options =>
                {
                    options.Endpoint = new Uri(otlpEndpoint);
                });
                break;

            case "console":
            default:
                tracing.AddConsoleExporter();
                break;
        }
    }

    private static void ConfigureMetricsExporter(MeterProviderBuilder metrics, IConfiguration configuration)
    {
        var exporterType = configuration["OpenTelemetry:Exporter"]?.ToLowerInvariant() ?? "console";
        var newRelicLicenseKey = configuration["NEW_RELIC_LICENSE_KEY"] ?? 
                                  configuration["OpenTelemetry:NewRelic:LicenseKey"];

        if (!string.IsNullOrEmpty(newRelicLicenseKey))
        {
            metrics.AddOtlpExporter(options =>
            {
                options.Endpoint = new Uri("https://otlp.nr-data.net:4317");
                options.Headers = $"api-key={newRelicLicenseKey}";
            });
            return;
        }

        switch (exporterType)
        {
            case "otlp":
                var otlpEndpoint = configuration["OpenTelemetry:OtlpEndpoint"] ?? "http://localhost:4317";
                metrics.AddOtlpExporter(options =>
                {
                    options.Endpoint = new Uri(otlpEndpoint);
                });
                break;

            case "console":
            default:
                metrics.AddConsoleExporter();
                break;
        }
    }
}

