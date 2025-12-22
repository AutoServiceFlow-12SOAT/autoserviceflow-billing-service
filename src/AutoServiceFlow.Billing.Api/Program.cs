using AutoServiceFlow.Billing.Api.Configurations;
using AutoServiceFlow.Billing.Api.ExceptionHandlers;
using AutoServiceFlow.Billing.Api.Middlewares;
using AutoServiceFlow.Billing.Api.Services;
using AutoServiceFlow.Billing.Application;
using AutoServiceFlow.Billing.Infrastructure;
using AutoServiceFlow.Billing.Infrastructure.Persistence.MongoDB.Context;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.AddSerilogLogging("billing-service");

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddOpenTelemetryObservability(builder.Configuration, "billing-service");
builder.Services.AddRateLimiting();
builder.Services.AddSecurityServices();
builder.Services.AddJwtAuthentication(builder.Configuration);

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddHealthChecks();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "AutoServiceFlow Billing Service", Version = "v1" });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    await DatabaseSeeder.SeedAsync(app.Services);
}

app.UseExceptionHandler();
app.UseSerilogRequestLogging();
app.UseSecurityMiddlewares(app.Environment);
app.UseJwtAuthentication();
app.UseRateLimiter();
app.UseIdempotency();

app.MapApiEndpoints();
app.MapHealthChecks("/health");

app.Run();

public partial class Program { }
