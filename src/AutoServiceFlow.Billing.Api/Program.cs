using AutoServiceFlow.Billing.Api.Configurations;
using AutoServiceFlow.Billing.Api.ExceptionHandlers;
using AutoServiceFlow.Billing.Api.Middlewares;
using AutoServiceFlow.Billing.Api.Services;
using AutoServiceFlow.Billing.Api.Swagger;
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
builder.Services.AddSwaggerServices();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Billing Service v1");
    c.RoutePrefix = "swagger";
});

if (app.Environment.IsDevelopment())
{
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
