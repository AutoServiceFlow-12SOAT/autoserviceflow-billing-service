using AutoServiceFlow.Billing.Api.Middlewares;
using FluentAssertions;
using Microsoft.AspNetCore.Builder;

namespace AutoServiceFlow.Billing.Tests.Api.Middlewares;

public class IdempotencyMiddlewareExtensionsTests
{
    [Fact]
    public void UseIdempotency_ShouldRegisterMiddleware()
    {
        var builder = WebApplication.CreateBuilder();
        var app = builder.Build();

        var result = app.UseIdempotency();

        result.Should().NotBeNull();
        result.Should().Be(app);
    }

    [Fact]
    public void UseIdempotency_CalledMultipleTimes_ShouldNotThrow()
    {
        var builder = WebApplication.CreateBuilder();
        var app = builder.Build();

        var act = () =>
        {
            app.UseIdempotency();
            app.UseIdempotency();
        };

        act.Should().NotThrow();
    }

    [Fact]
    public void UseIdempotency_ShouldReturnSameApplicationBuilder()
    {
        var builder = WebApplication.CreateBuilder();
        var app = builder.Build();

        var result1 = app.UseIdempotency();
        var result2 = app.UseIdempotency();

        result1.Should().BeSameAs(app);
        result2.Should().BeSameAs(app);
    }
}

