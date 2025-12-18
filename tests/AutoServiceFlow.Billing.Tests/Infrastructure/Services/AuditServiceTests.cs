using AutoServiceFlow.Billing.Domain.Entities.AuditEntities;
using AutoServiceFlow.Billing.Domain.Interfaces.AuditInterfaces;
using AutoServiceFlow.Billing.Infrastructure.Services;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using NSubstitute;
using System.Security.Claims;

namespace AutoServiceFlow.Billing.Tests.Infrastructure.Services;

public class AuditServiceTests
{
    private readonly IAuditRepository _auditRepository;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<AuditService> _logger;
    private readonly AuditService _sut;

    public AuditServiceTests()
    {
        _auditRepository = Substitute.For<IAuditRepository>();
        _httpContextAccessor = Substitute.For<IHttpContextAccessor>();
        _logger = Substitute.For<ILogger<AuditService>>();
        _sut = new AuditService(_auditRepository, _httpContextAccessor, _logger);
    }

    [Fact]
    public async Task LogAsync_WithValidData_ShouldCallRepository()
    {
        _httpContextAccessor.HttpContext.Returns((HttpContext?)null);

        await _sut.LogAsync("Budget", "budget-123", "Created", null, "{\"status\":\"Draft\"}", 100.00m, "Additional info");

        await _auditRepository.Received(1).AddAsync(Arg.Is<AuditLog>(a => 
            a.EntityType == "Budget" && 
            a.EntityId == "budget-123" &&
            a.Action == "Created"), 
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task LogAsync_WithHttpContext_ShouldExtractUserInfo()
    {
        var context = new DefaultHttpContext();
        var claims = new List<Claim>
        {
            new("sub", "user-123"),
            new("name", "Carlos Silva")
        };
        context.User = new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));
        context.Connection.RemoteIpAddress = System.Net.IPAddress.Parse("192.168.1.1");
        context.Request.Headers["User-Agent"] = "TestBrowser/1.0";
        _httpContextAccessor.HttpContext.Returns(context);

        await _sut.LogAsync("Payment", "pay-456", "Completed");

        await _auditRepository.Received(1).AddAsync(Arg.Is<AuditLog>(a => 
            a.UserId == "user-123" && 
            a.UserName == "Carlos Silva" &&
            a.IpAddress == "192.168.1.1" &&
            a.UserAgent == "TestBrowser/1.0"), 
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task LogAsync_WithForwardedForHeader_ShouldUseFirstIp()
    {
        var context = new DefaultHttpContext();
        context.Request.Headers["X-Forwarded-For"] = "10.0.0.1, 192.168.1.1, 172.16.0.1";
        _httpContextAccessor.HttpContext.Returns(context);

        await _sut.LogAsync("Budget", "budget-789", "Updated");

        await _auditRepository.Received(1).AddAsync(Arg.Is<AuditLog>(a => a.IpAddress == "10.0.0.1"), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task LogAsync_WithAlternateUserIdClaim_ShouldFallback()
    {
        var context = new DefaultHttpContext();
        var claims = new List<Claim>
        {
            new("user_id", "alt-user-456"),
            new("email", "user@example.com")
        };
        context.User = new ClaimsPrincipal(new ClaimsIdentity(claims, "test"));
        _httpContextAccessor.HttpContext.Returns(context);

        await _sut.LogAsync("Payment", "pay-101", "Refunded");

        await _auditRepository.Received(1).AddAsync(Arg.Is<AuditLog>(a => 
            a.UserId == "alt-user-456" && 
            a.UserName == "user@example.com"), 
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task LogAsync_WhenRepositoryThrows_ShouldNotRethrow()
    {
        _httpContextAccessor.HttpContext.Returns((HttpContext?)null);
        _auditRepository.When(x => x.AddAsync(Arg.Any<AuditLog>(), Arg.Any<CancellationToken>()))
            .Do(_ => throw new Exception("Repository error"));

        var act = async () => await _sut.LogAsync("Budget", "budget-error", "Failed");

        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task LogAsync_WithNullContext_ShouldLogWithNullUserInfo()
    {
        _httpContextAccessor.HttpContext.Returns((HttpContext?)null);

        await _sut.LogAsync("Budget", "budget-anon", "Viewed");

        await _auditRepository.Received(1).AddAsync(Arg.Is<AuditLog>(a => 
            a.UserId == null && 
            a.UserName == null &&
            a.IpAddress == null &&
            a.UserAgent == null), 
            Arg.Any<CancellationToken>());
    }
}
