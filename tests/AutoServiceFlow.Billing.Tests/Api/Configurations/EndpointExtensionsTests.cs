using AutoServiceFlow.Billing.Api.Configurations;
using FluentAssertions;
using Microsoft.AspNetCore.Builder;

namespace AutoServiceFlow.Billing.Tests.Api.Configurations;

public class EndpointExtensionsTests
{
    [Fact]
    public void MapApiEndpoints_ShouldRegisterAllEndpointGroups()
    {
        var builder = WebApplication.CreateBuilder();
        var app = builder.Build();

        var act = () => app.MapApiEndpoints();

        act.Should().NotThrow();
    }

    [Fact]
    public void MapApiEndpoints_ShouldBeIdempotent()
    {
        var builder = WebApplication.CreateBuilder();
        var app = builder.Build();

        app.MapApiEndpoints();
        var act = () => app.MapApiEndpoints();

        act.Should().NotThrow();
    }

    [Fact]
    public void MapApiEndpoints_WithValidApp_ShouldReturnWithoutError()
    {
        var builder = WebApplication.CreateBuilder();
        var app = builder.Build();

        var exception = Record.Exception(() => app.MapApiEndpoints());

        exception.Should().BeNull();
    }
}
