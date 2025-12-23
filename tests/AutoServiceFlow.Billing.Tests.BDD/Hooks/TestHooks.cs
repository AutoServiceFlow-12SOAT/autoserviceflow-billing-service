using AutoServiceFlow.Billing.Application.Services;
using AutoServiceFlow.Billing.Infrastructure.Persistence.MongoDB.Context;
using MassTransit;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using NSubstitute;
using Reqnroll;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace AutoServiceFlow.Billing.Tests.BDD.Hooks;

[Binding]
public class TestHooks
{
    private static WebApplicationFactory<Program>? _factory;
    private static HttpClient? _client;

    [BeforeTestRun]
    public static void BeforeTestRun()
    {
        _factory = new BddWebApplicationFactory();
        _client = _factory.CreateClient();
    }

    [AfterTestRun]
    public static void AfterTestRun()
    {
        _client?.Dispose();
        _factory?.Dispose();
    }

    [BeforeScenario]
    public void BeforeScenario(ScenarioContext scenarioContext)
    {
        scenarioContext["HttpClient"] = _client;
        scenarioContext["Factory"] = _factory;
    }
}

public class BddWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        // Set environment variable for MongoDB to use test connection
        Environment.SetEnvironmentVariable("MongoDB__ConnectionString", "mongodb://localhost:27017");
        Environment.SetEnvironmentVariable("MongoDB__DatabaseName", "test_db");

        builder.ConfigureServices(services =>
        {
            // Remove real MongoDB registrations
            var mongoDescriptor = services.FirstOrDefault(d => d.ServiceType == typeof(MongoDbContext));
            if (mongoDescriptor != null)
                services.Remove(mongoDescriptor);

            // Mock MongoDB with in-memory collections
            var mockMongoClient = Substitute.For<IMongoClient>();
            var mockDatabase = Substitute.For<IMongoDatabase>();
            
            // Mock collections
            var mockBudgetCollection = Substitute.For<IMongoCollection<object>>();
            var mockPaymentCollection = Substitute.For<IMongoCollection<object>>();
            
            mockMongoClient.GetDatabase(Arg.Any<string>(), Arg.Any<MongoDatabaseSettings>())
                .Returns(mockDatabase);
            
            services.AddSingleton(mockMongoClient);
            services.AddSingleton(mockDatabase);

            // Create a mock MongoDbContext
            var mockContext = Substitute.For<MongoDbContext>("mongodb://localhost:27017", "test_db");
            services.AddSingleton(mockContext);

            // Mock MassTransit
            services.RemoveAll<IPublishEndpoint>();
            services.AddSingleton(Substitute.For<IPublishEndpoint>());

            // Mock MercadoPago
            services.RemoveAll<IMercadoPagoService>();
            var mockMercadoPago = Substitute.For<IMercadoPagoService>();
            services.AddSingleton(mockMercadoPago);

            // Authentication
            services.AddAuthentication("TestScheme")
                .AddScheme<AuthenticationSchemeOptions, BddTestAuthHandler>("TestScheme", options => { });

            services.AddAuthorization(options =>
            {
                options.AddPolicy("Authenticated", policy => policy.RequireAuthenticatedUser());
                options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
                options.AddPolicy("TechnicianOrAdmin", policy => policy.RequireRole("Technician", "Admin"));
            });
        });
    }
}

public class BddTestAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public static string? CurrentRole { get; set; } = "Admin";
    public static string? CurrentUserId { get; set; } = "test-user-id";
    public static string? CurrentCpf { get; set; }
    public static bool IsAuthenticated { get; set; } = true;

    public BddTestAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!IsAuthenticated)
        {
            return Task.FromResult(AuthenticateResult.Fail("Not authenticated"));
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, CurrentUserId ?? "test-user"),
            new(ClaimTypes.Name, "Test User"),
            new(ClaimTypes.Email, "test@example.com"),
        };

        if (!string.IsNullOrEmpty(CurrentRole))
        {
            claims.Add(new Claim(ClaimTypes.Role, CurrentRole));
        }

        if (!string.IsNullOrEmpty(CurrentCpf))
        {
            claims.Add(new Claim("cpf", CurrentCpf));
        }

        var identity = new ClaimsIdentity(claims, "TestScheme");
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, "TestScheme");

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}

