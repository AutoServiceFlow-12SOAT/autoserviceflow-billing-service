using AutoServiceFlow.Billing.Domain.Entities.AuditEntities;
using AutoServiceFlow.Billing.Infrastructure.Persistence.MongoDB.Context;
using AutoServiceFlow.Billing.Infrastructure.Persistence.MongoDB.Repositories.AuditRepositories;
using FluentAssertions;
using Testcontainers.MongoDb;

namespace AutoServiceFlow.Billing.Tests.Infrastructure.Repositories;

public class AuditRepositoryIntegrationTests : IAsyncLifetime
{
    private readonly MongoDbContainer _mongoContainer = new MongoDbBuilder().Build();
    private MongoDbContext _context = null!;
    private AuditRepository _repository = null!;

    public async Task InitializeAsync()
    {
        await _mongoContainer.StartAsync();
        _context = new MongoDbContext(_mongoContainer.GetConnectionString(), "test_billing");
        _repository = new AuditRepository(_context);
    }

    public async Task DisposeAsync()
    {
        await _mongoContainer.DisposeAsync();
    }

    [Fact]
    public async Task AddAsync_ShouldInsertAuditLog()
    {
        var log = AuditLog.Create("Budget", Guid.NewGuid().ToString(), "Created", userId: "user-1");

        await _repository.AddAsync(log);

        var logs = await _repository.GetByEntityAsync("Budget", log.EntityId);
        logs.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetByEntityAsync_ShouldReturnLogs()
    {
        var entityId = Guid.NewGuid().ToString();
        var log1 = AuditLog.Create("Budget", entityId, "Created");
        var log2 = AuditLog.Create("Budget", entityId, "Updated");

        await _repository.AddAsync(log1);
        await _repository.AddAsync(log2);

        var logs = await _repository.GetByEntityAsync("Budget", entityId);

        logs.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetByEntityAsync_WhenNoLogs_ShouldReturnEmpty()
    {
        var logs = await _repository.GetByEntityAsync("Payment", "nonexistent-id");

        logs.Should().BeEmpty();
    }

    [Fact]
    public async Task GetByDateRangeAsync_ShouldReturnFilteredLogs()
    {
        var now = DateTime.UtcNow;
        var log = AuditLog.Create("Budget", Guid.NewGuid().ToString(), AuditActions.BudgetCreated);
        await _repository.AddAsync(log);

        var logs = await _repository.GetByDateRangeAsync(now.AddMinutes(-1), now.AddMinutes(1), 1, 10);

        logs.Should().NotBeEmpty();
    }

    [Fact]
    public async Task CountAsync_ShouldReturnCorrectCount()
    {
        var initialCount = await _repository.CountAsync();

        await _repository.AddAsync(AuditLog.Create("Budget", Guid.NewGuid().ToString(), "Action1"));
        await _repository.AddAsync(AuditLog.Create("Budget", Guid.NewGuid().ToString(), "Action2"));

        var newCount = await _repository.CountAsync();

        newCount.Should().Be(initialCount + 2);
    }
}
