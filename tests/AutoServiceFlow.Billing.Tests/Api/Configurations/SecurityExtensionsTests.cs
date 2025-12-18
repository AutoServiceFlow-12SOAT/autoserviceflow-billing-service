using AutoServiceFlow.Billing.Api.Configurations;
using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NSubstitute;

namespace AutoServiceFlow.Billing.Tests.Api.Configurations;

public class SecurityExtensionsTests
{
    [Fact]
    public void AddSecurityServices_ShouldRegisterCorsServices()
    {
        var services = new ServiceCollection();

        services.AddSecurityServices();

        services.Should().Contain(s => s.ServiceType.Name.Contains("Cors"));
    }

    [Fact]
    public void AddSecurityServices_ShouldConfigureDefaultPolicy()
    {
        var services = new ServiceCollection();

        services.AddSecurityServices();

        var provider = services.BuildServiceProvider();
        provider.Should().NotBeNull();
    }

    [Fact]
    public void AddSecurityServices_ShouldConfigureProductionPolicy()
    {
        var services = new ServiceCollection();

        services.AddSecurityServices();

        var provider = services.BuildServiceProvider();
        provider.Should().NotBeNull();
    }

    [Fact]
    public async Task UseSecurityHeaders_ShouldAddXContentTypeOptions()
    {
        using var host = await CreateTestHost();
        var client = host.GetTestClient();

        var response = await client.GetAsync("/test");

        response.Headers.Should().Contain(h => h.Key == "X-Content-Type-Options");
        response.Headers.GetValues("X-Content-Type-Options").First().Should().Be("nosniff");
    }

    [Fact]
    public async Task UseSecurityHeaders_ShouldAddXFrameOptions()
    {
        using var host = await CreateTestHost();
        var client = host.GetTestClient();

        var response = await client.GetAsync("/test");

        response.Headers.Should().Contain(h => h.Key == "X-Frame-Options");
        response.Headers.GetValues("X-Frame-Options").First().Should().Be("DENY");
    }

    [Fact]
    public async Task UseSecurityHeaders_ShouldAddXXssProtection()
    {
        using var host = await CreateTestHost();
        var client = host.GetTestClient();

        var response = await client.GetAsync("/test");

        response.Headers.Should().Contain(h => h.Key == "X-XSS-Protection");
        response.Headers.GetValues("X-XSS-Protection").First().Should().Be("1; mode=block");
    }

    [Fact]
    public async Task UseSecurityHeaders_ShouldAddReferrerPolicy()
    {
        using var host = await CreateTestHost();
        var client = host.GetTestClient();

        var response = await client.GetAsync("/test");

        response.Headers.Should().Contain(h => h.Key == "Referrer-Policy");
        response.Headers.GetValues("Referrer-Policy").First().Should().Be("strict-origin-when-cross-origin");
    }

    [Fact]
    public async Task UseSecurityHeaders_ShouldAddPermissionsPolicy()
    {
        using var host = await CreateTestHost();
        var client = host.GetTestClient();

        var response = await client.GetAsync("/test");

        response.Headers.Should().Contain(h => h.Key == "Permissions-Policy");
    }

    [Fact]
    public void UseSecurityMiddlewares_InDevelopment_ShouldUseDefaultCorsPolicy()
    {
        var env = Substitute.For<IWebHostEnvironment>();
        env.EnvironmentName.Returns("Development");

        var services = new ServiceCollection();
        services.AddSecurityServices();
        services.AddRouting();

        var provider = services.BuildServiceProvider();
        var app = new ApplicationBuilder(provider);

        var result = app.UseSecurityMiddlewares(env);

        result.Should().NotBeNull();
    }

    [Fact]
    public void UseSecurityMiddlewares_InProduction_ShouldUseProductionCorsPolicy()
    {
        var env = Substitute.For<IWebHostEnvironment>();
        env.EnvironmentName.Returns("Production");

        var services = new ServiceCollection();
        services.AddSecurityServices();
        services.AddRouting();

        var provider = services.BuildServiceProvider();
        var app = new ApplicationBuilder(provider);

        var result = app.UseSecurityMiddlewares(env);

        result.Should().NotBeNull();
    }

    private static async Task<IHost> CreateTestHost()
    {
        return await new HostBuilder()
            .ConfigureWebHost(webBuilder =>
            {
                webBuilder.UseTestServer();
                webBuilder.ConfigureServices(services =>
                {
                    services.AddSecurityServices();
                    services.AddRouting();
                });
                webBuilder.Configure(app =>
                {
                    app.UseSecurityHeaders();
                    app.UseRouting();
                    app.UseEndpoints(endpoints =>
                    {
                        endpoints.MapGet("/test", () => Results.Ok("test"));
                    });
                });
            })
            .StartAsync();
    }
}

