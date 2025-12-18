using AutoServiceFlow.Billing.Api.Middlewares;
using AutoServiceFlow.Billing.Domain.Entities.IdempotencyEntities;
using AutoServiceFlow.Billing.Domain.Interfaces.IdempotencyInterfaces;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using NSubstitute;
using System.Text;

namespace AutoServiceFlow.Billing.Tests.Api.Middlewares;

public class IdempotencyMiddlewareTests
{
    private readonly IIdempotencyRepository _idempotencyRepository;
    private readonly ILogger<IdempotencyMiddleware> _logger;

    public IdempotencyMiddlewareTests()
    {
        _idempotencyRepository = Substitute.For<IIdempotencyRepository>();
        _logger = Substitute.For<ILogger<IdempotencyMiddleware>>();
    }

    private IdempotencyMiddleware CreateMiddleware(RequestDelegate next)
    {
        return new IdempotencyMiddleware(next, _logger);
    }

    [Fact]
    public async Task InvokeAsync_GetRequest_ShouldSkipIdempotency()
    {
        var nextCalled = false;
        RequestDelegate next = _ => { nextCalled = true; return Task.CompletedTask; };
        var middleware = CreateMiddleware(next);
        var context = new DefaultHttpContext();
        context.Request.Method = HttpMethods.Get;
        context.Request.Path = "/api/budgets";

        await middleware.InvokeAsync(context, _idempotencyRepository);

        nextCalled.Should().BeTrue();
        await _idempotencyRepository.DidNotReceive().GetByKeyAsync(Arg.Any<string>());
    }

    [Fact]
    public async Task InvokeAsync_NonIdempotentPath_ShouldSkipIdempotency()
    {
        var nextCalled = false;
        RequestDelegate next = _ => { nextCalled = true; return Task.CompletedTask; };
        var middleware = CreateMiddleware(next);
        var context = new DefaultHttpContext();
        context.Request.Method = HttpMethods.Post;
        context.Request.Path = "/api/other-endpoint";

        await middleware.InvokeAsync(context, _idempotencyRepository);

        nextCalled.Should().BeTrue();
    }

    [Fact]
    public async Task InvokeAsync_PostToBudgets_WithoutIdempotencyKey_ShouldReturn400()
    {
        RequestDelegate next = _ => Task.CompletedTask;
        var middleware = CreateMiddleware(next);
        var context = new DefaultHttpContext();
        context.Request.Method = HttpMethods.Post;
        context.Request.Path = "/api/budgets";
        context.Response.Body = new MemoryStream();

        await middleware.InvokeAsync(context, _idempotencyRepository);

        context.Response.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
    }

    [Fact]
    public async Task InvokeAsync_PostToPayments_WithIdempotencyKey_NewRequest_ShouldProcess()
    {
        var nextCalled = false;
        RequestDelegate next = ctx => 
        { 
            nextCalled = true;
            ctx.Response.StatusCode = 201;
            return ctx.Response.WriteAsync("{}");
        };
        var middleware = CreateMiddleware(next);
        var context = new DefaultHttpContext();
        context.Request.Method = HttpMethods.Post;
        context.Request.Path = "/api/payments";
        context.Request.Headers["X-Idempotency-Key"] = "test-key-123";
        context.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes("{}"));
        context.Response.Body = new MemoryStream();
        
        _idempotencyRepository.GetByKeyAsync("test-key-123").Returns((IdempotencyKey?)null);

        await middleware.InvokeAsync(context, _idempotencyRepository);

        nextCalled.Should().BeTrue();
        await _idempotencyRepository.Received(1).AddAsync(Arg.Any<IdempotencyKey>());
    }

    [Fact]
    public async Task InvokeAsync_WithExistingKey_SameHash_WithResponse_ShouldReturnCached()
    {
        RequestDelegate next = _ => Task.CompletedTask;
        var middleware = CreateMiddleware(next);
        var context = new DefaultHttpContext();
        context.Request.Method = HttpMethods.Post;
        context.Request.Path = "/api/budgets";
        context.Request.Headers["X-Idempotency-Key"] = "existing-key";
        context.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes("{}"));
        context.Response.Body = new MemoryStream();

        var existingKey = IdempotencyKey.Create("existing-key", ComputeHash("{}"));
        existingKey.SetResponse("{\"id\":\"cached\"}", 201);
        _idempotencyRepository.GetByKeyAsync("existing-key").Returns(existingKey);

        await middleware.InvokeAsync(context, _idempotencyRepository);

        context.Response.StatusCode.Should().Be(201);
    }

    [Fact]
    public async Task InvokeAsync_WithExistingKey_DifferentHash_ShouldReturn409()
    {
        RequestDelegate next = _ => Task.CompletedTask;
        var middleware = CreateMiddleware(next);
        var context = new DefaultHttpContext();
        context.Request.Method = HttpMethods.Post;
        context.Request.Path = "/api/budgets";
        context.Request.Headers["X-Idempotency-Key"] = "existing-key";
        context.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes("{\"new\":\"data\"}"));
        context.Response.Body = new MemoryStream();

        var existingKey = IdempotencyKey.Create("existing-key", "different-hash");
        _idempotencyRepository.GetByKeyAsync("existing-key").Returns(existingKey);

        await middleware.InvokeAsync(context, _idempotencyRepository);

        context.Response.StatusCode.Should().Be(StatusCodes.Status409Conflict);
    }

    [Fact]
    public async Task InvokeAsync_ApproveEndpoint_ShouldApplyIdempotency()
    {
        RequestDelegate next = _ => Task.CompletedTask;
        var middleware = CreateMiddleware(next);
        var context = new DefaultHttpContext();
        context.Request.Method = HttpMethods.Post;
        context.Request.Path = "/api/budgets/123/approve";
        context.Response.Body = new MemoryStream();

        await middleware.InvokeAsync(context, _idempotencyRepository);

        context.Response.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
    }

    [Fact]
    public async Task InvokeAsync_RejectEndpoint_ShouldApplyIdempotency()
    {
        RequestDelegate next = _ => Task.CompletedTask;
        var middleware = CreateMiddleware(next);
        var context = new DefaultHttpContext();
        context.Request.Method = HttpMethods.Post;
        context.Request.Path = "/api/budgets/123/reject";
        context.Response.Body = new MemoryStream();

        await middleware.InvokeAsync(context, _idempotencyRepository);

        context.Response.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
    }

    private static string ComputeHash(string input)
    {
        var bytes = System.Security.Cryptography.SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToBase64String(bytes);
    }
}

