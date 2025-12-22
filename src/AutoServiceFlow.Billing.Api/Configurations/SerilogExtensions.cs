using Serilog;
using Serilog.Events;
using Serilog.Formatting.Compact;

namespace AutoServiceFlow.Billing.Api.Configurations;

public static class SerilogExtensions
{
    public static IHostBuilder AddSerilogLogging(this IHostBuilder hostBuilder, string serviceName = "billing-service")
    {
        return hostBuilder.UseSerilog((context, services, configuration) =>
        {
            var environment = context.HostingEnvironment.EnvironmentName;

            configuration
                .ReadFrom.Configuration(context.Configuration)
                .ReadFrom.Services(services)
                .Enrich.FromLogContext()
                .Enrich.WithMachineName()
                .Enrich.WithEnvironmentName()
                .Enrich.WithProperty("ServiceName", serviceName)
                .Enrich.WithProperty("Application", "autoserviceflow")
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
                .MinimumLevel.Override("System", LogEventLevel.Warning)
                .MinimumLevel.Override("Microsoft.AspNetCore.Authentication", LogEventLevel.Warning);

            if (environment == "Development")
            {
                configuration
                    .MinimumLevel.Debug()
                    .WriteTo.Console(outputTemplate: 
                        "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}");
            }
            else
            {
                configuration
                    .MinimumLevel.Information()
                    .WriteTo.Console(new CompactJsonFormatter());
            }

            var newRelicLicenseKey = context.Configuration["NEW_RELIC_LICENSE_KEY"];
            if (!string.IsNullOrEmpty(newRelicLicenseKey))
            {
                configuration.WriteTo.Console(new CompactJsonFormatter());
            }
        });
    }

    public static WebApplicationBuilder AddSerilogLogging(this WebApplicationBuilder builder, string serviceName = "billing-service")
    {
        builder.Host.AddSerilogLogging(serviceName);
        return builder;
    }
}

