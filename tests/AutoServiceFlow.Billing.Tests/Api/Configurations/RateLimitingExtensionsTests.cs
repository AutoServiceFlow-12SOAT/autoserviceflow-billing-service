using AutoServiceFlow.Billing.Api.Configurations;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;

namespace AutoServiceFlow.Billing.Tests.Api.Configurations;

public class RateLimitingExtensionsTests
{
    [Fact]
    public void AddRateLimiting_ShouldRegisterServices()
    {
        var services = new ServiceCollection();

        services.AddRateLimiting();

        services.Should().NotBeEmpty();
    }

    [Fact]
    public void AddRateLimiting_ShouldReturnServiceCollection()
    {
        var services = new ServiceCollection();

        var result = services.AddRateLimiting();

        result.Should().BeSameAs(services);
    }

    [Fact]
    public void AddRateLimiting_ShouldNotThrowException()
    {
        var services = new ServiceCollection();

        var action = () => services.AddRateLimiting();

        action.Should().NotThrow();
    }

    [Fact]
    public void AddRateLimiting_CalledMultipleTimes_ShouldNotThrow()
    {
        var services = new ServiceCollection();

        var action = () =>
        {
            services.AddRateLimiting();
            services.AddRateLimiting();
        };

        action.Should().NotThrow();
    }

    [Fact]
    public void AddRateLimiting_ShouldBuildProvider()
    {
        var services = new ServiceCollection();
        services.AddRateLimiting();

        var provider = services.BuildServiceProvider();

        provider.Should().NotBeNull();
    }
}
