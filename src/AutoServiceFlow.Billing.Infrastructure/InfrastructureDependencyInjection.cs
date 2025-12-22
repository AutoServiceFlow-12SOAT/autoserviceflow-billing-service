using AutoServiceFlow.Billing.Application.Services;
using AutoServiceFlow.Billing.Domain.Interfaces;
using AutoServiceFlow.Billing.Domain.Interfaces.AuditInterfaces;
using AutoServiceFlow.Billing.Domain.Interfaces.BudgetInterfaces;
using AutoServiceFlow.Billing.Domain.Interfaces.IdempotencyInterfaces;
using AutoServiceFlow.Billing.Domain.Interfaces.PaymentInterfaces;
using AutoServiceFlow.Billing.Infrastructure.Messaging.Consumers;
using AutoServiceFlow.Billing.Infrastructure.Persistence;
using AutoServiceFlow.Billing.Infrastructure.Persistence.MongoDB.Context;
using AutoServiceFlow.Billing.Infrastructure.Persistence.MongoDB.Repositories.AuditRepositories;
using AutoServiceFlow.Billing.Infrastructure.Persistence.MongoDB.Repositories.BudgetRepositories;
using AutoServiceFlow.Billing.Infrastructure.Persistence.MongoDB.Repositories.IdempotencyRepositories;
using AutoServiceFlow.Billing.Infrastructure.Persistence.MongoDB.Repositories.PaymentRepositories;
using AutoServiceFlow.Billing.Infrastructure.Services;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AutoServiceFlow.Billing.Infrastructure;

public static class InfrastructureDependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("MongoDb")
            ?? throw new InvalidOperationException("MongoDB connection string not configured. Set 'ConnectionStrings:MongoDb' in appsettings.json or environment variables.");
        
        var databaseName = configuration["MongoDb:DatabaseName"]
            ?? throw new InvalidOperationException("MongoDB database name not configured. Set 'MongoDb:DatabaseName' in appsettings.json or environment variables.");

        services.AddSingleton(new MongoDbContext(connectionString, databaseName));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IBudgetRepository, BudgetRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IIdempotencyRepository, IdempotencyRepository>();
        services.AddScoped<IAuditRepository, AuditRepository>();
        services.AddScoped<IAuditService, AuditService>();
        services.AddSingleton<IWebhookSignatureValidator, WebhookSignatureValidator>();

        services.AddHttpClient<IMercadoPagoService, MercadoPagoService>();

        services.AddHttpContextAccessor();
        services.AddMessaging(configuration);

        return services;
    }

    private static IServiceCollection AddMessaging(this IServiceCollection services, IConfiguration configuration)
    {
        var rabbitMqHost = configuration["RabbitMQ:Host"] ?? "localhost";
        var rabbitMqUser = configuration["RabbitMQ:Username"] ?? "guest";
        var rabbitMqPass = configuration["RabbitMQ:Password"] ?? "guest";

        services.AddMassTransit(x =>
        {
            x.AddConsumer<OrderCreatedConsumer>();
            x.AddConsumer<OrderCancelledConsumer>();

            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(rabbitMqHost, "/", h =>
                {
                    h.Username(rabbitMqUser);
                    h.Password(rabbitMqPass);
                });

                cfg.ConfigureEndpoints(context);
            });
        });

        return services;
    }
}

