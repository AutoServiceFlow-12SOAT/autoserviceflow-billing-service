using AutoServiceFlow.Billing.Domain.Entities.IdempotencyEntities;
using AutoServiceFlow.Billing.Infrastructure.Persistence.MongoDB.Context;
using AutoServiceFlow.Billing.Infrastructure.Persistence.MongoDB.Repositories.IdempotencyRepositories;
using FluentAssertions;
using Testcontainers.MongoDb;

namespace AutoServiceFlow.Billing.Tests.Infrastructure.Repositories;

public class IdempotencyRepositoryIntegrationTests : IAsyncLifetime
{
    private readonly MongoDbContainer _mongoContainer = new MongoDbBuilder().Build();
    private MongoDbContext _context = null!;
    private IdempotencyRepository _repository = null!;

    public async Task InitializeAsync()
    {
        await _mongoContainer.StartAsync();
        _context = new MongoDbContext(_mongoContainer.GetConnectionString(), "test_billing");
        _repository = new IdempotencyRepository(_context);
    }

    public async Task DisposeAsync()
    {
        await _mongoContainer.DisposeAsync();
    }

    [Fact]
    public async Task AddAsync_ShouldInsertKey()
    {
        var key = IdempotencyKey.Create("test-key-1", "hash-123");

        await _repository.AddAsync(key);

        var retrieved = await _repository.GetByKeyAsync("test-key-1");
        retrieved.Should().NotBeNull();
        retrieved!.Key.Should().Be("test-key-1");
    }

    [Fact]
    public async Task GetByKeyAsync_WhenNotExists_ShouldReturnNull()
    {
        var result = await _repository.GetByKeyAsync("nonexistent-key");

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByKeyAsync_ShouldReturnCorrectKey()
    {
        var key = IdempotencyKey.Create("test-key-2", "hash-456");
        await _repository.AddAsync(key);

        var result = await _repository.GetByKeyAsync("test-key-2");

        result.Should().NotBeNull();
        result!.RequestHash.Should().Be("hash-456");
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyKey()
    {
        var key = IdempotencyKey.Create("test-key-3", "hash-789");
        await _repository.AddAsync(key);

        key.SetResponse("{\"result\":\"ok\"}", 200);
        await _repository.UpdateAsync(key);

        var updated = await _repository.GetByKeyAsync("test-key-3");
        updated!.ResponseBody.Should().Be("{\"result\":\"ok\"}");
        updated.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task MultipleKeys_ShouldBeIndependent()
    {
        var key1 = IdempotencyKey.Create("key-a", "hash-a");
        var key2 = IdempotencyKey.Create("key-b", "hash-b");

        await _repository.AddAsync(key1);
        await _repository.AddAsync(key2);

        var result1 = await _repository.GetByKeyAsync("key-a");
        var result2 = await _repository.GetByKeyAsync("key-b");

        result1!.RequestHash.Should().Be("hash-a");
        result2!.RequestHash.Should().Be("hash-b");
    }

    [Fact]
    public async Task DeleteExpiredAsync_ShouldNotThrow()
    {
        var act = async () => await _repository.DeleteExpiredAsync();

        await act.Should().NotThrowAsync();
    }
}
