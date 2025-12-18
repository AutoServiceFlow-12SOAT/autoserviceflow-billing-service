using AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;
using AutoServiceFlow.Billing.Domain.Enums;
using AutoServiceFlow.Billing.Domain.ValueObjects.Common;
using AutoServiceFlow.Billing.Infrastructure.Persistence.MongoDB.Context;
using AutoServiceFlow.Billing.Infrastructure.Persistence.MongoDB.Repositories.BudgetRepositories;
using FluentAssertions;
using Testcontainers.MongoDb;

namespace AutoServiceFlow.Billing.Tests.Infrastructure.Repositories;

public class BudgetRepositoryIntegrationTests : IAsyncLifetime
{
    private readonly MongoDbContainer _mongoContainer = new MongoDbBuilder().Build();
    private MongoDbContext _context = null!;
    private BudgetRepository _repository = null!;

    public async Task InitializeAsync()
    {
        await _mongoContainer.StartAsync();
        _context = new MongoDbContext(_mongoContainer.GetConnectionString(), "test_billing");
        _repository = new BudgetRepository(_context);
    }

    public async Task DisposeAsync()
    {
        await _mongoContainer.DisposeAsync();
    }

    private static Budget CreateTestBudget(string? orderCode = null)
    {
        return Budget.Create(
            Guid.NewGuid(),
            orderCode ?? $"ORD-{Guid.NewGuid():N}".Substring(0, 12),
            Guid.NewGuid(),
            "Cliente Teste",
            "cliente@teste.com",
            Guid.NewGuid(),
            "Veículo Teste",
            DateTime.UtcNow
        );
    }

    [Fact]
    public async Task AddAsync_ShouldInsertBudget()
    {
        var budget = CreateTestBudget();

        await _repository.AddAsync(budget);

        var retrieved = await _repository.GetByIdAsync(budget.Id);
        retrieved.Should().NotBeNull();
        retrieved!.Id.Should().Be(budget.Id);
    }

    [Fact]
    public async Task GetByIdAsync_WhenNotExists_ShouldReturnNull()
    {
        var result = await _repository.GetByIdAsync(Guid.NewGuid());

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByCodeAsync_ShouldReturnBudget()
    {
        var budget = CreateTestBudget();
        await _repository.AddAsync(budget);

        var result = await _repository.GetByCodeAsync(budget.Code.Value);

        result.Should().NotBeNull();
        result!.Code.Value.Should().Be(budget.Code.Value);
    }

    [Fact]
    public async Task GetByCodeAsync_WhenNotExists_ShouldReturnNull()
    {
        var result = await _repository.GetByCodeAsync("NONEXISTENT");

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByOrderIdAsync_ShouldReturnBudget()
    {
        var budget = CreateTestBudget();
        await _repository.AddAsync(budget);

        var result = await _repository.GetByOrderIdAsync(budget.OrderId);

        result.Should().NotBeNull();
        result!.OrderId.Should().Be(budget.OrderId);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnPaginatedList()
    {
        for (int i = 0; i < 5; i++)
        {
            await _repository.AddAsync(CreateTestBudget($"ORD-TEST-{i:000}"));
        }

        var result = await _repository.GetAllAsync(1, 3);

        result.Should().HaveCount(3);
    }

    [Fact]
    public async Task GetByStatusAsync_ShouldReturnFilteredList()
    {
        var pendingBudget = CreateTestBudget("ORD-PENDING-1");
        await _repository.AddAsync(pendingBudget);

        var result = await _repository.GetByStatusAsync(BudgetStatus.Pending, 1, 10);

        result.Should().NotBeEmpty();
        result.All(b => b.Status == BudgetStatus.Pending).Should().BeTrue();
    }

    [Fact]
    public async Task GetByClientIdAsync_ShouldReturnFilteredList()
    {
        var clientId = Guid.NewGuid();
        var budget = Budget.Create(
            Guid.NewGuid(),
            $"ORD-CLI-{Guid.NewGuid():N}".Substring(0, 12),
            clientId,
            "Cliente Específico",
            "cliente@especifico.com",
            Guid.NewGuid(),
            "Veículo do Cliente",
            DateTime.UtcNow
        );
        await _repository.AddAsync(budget);

        var result = await _repository.GetByClientIdAsync(clientId, 1, 10);

        result.Should().NotBeEmpty();
    }

    [Fact]
    public async Task CountAsync_ShouldReturnCorrectCount()
    {
        var initialCount = await _repository.CountAsync();

        await _repository.AddAsync(CreateTestBudget("ORD-COUNT-01"));
        await _repository.AddAsync(CreateTestBudget("ORD-COUNT-02"));

        var newCount = await _repository.CountAsync();

        newCount.Should().Be(initialCount + 2);
    }

    [Fact]
    public async Task CountByStatusAsync_ShouldReturnCorrectCount()
    {
        await _repository.AddAsync(CreateTestBudget("ORD-STATUS-01"));

        var count = await _repository.CountByStatusAsync(BudgetStatus.Pending);

        count.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyBudget()
    {
        var budget = CreateTestBudget();
        await _repository.AddAsync(budget);

        budget.AddItem(BudgetItem.CreateService("Serviço Teste", "Descrição", Money.From(100)));
        await _repository.UpdateAsync(budget);

        var updated = await _repository.GetByIdAsync(budget.Id);
        updated!.Items.Should().HaveCount(1);
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveBudget()
    {
        var budget = CreateTestBudget();
        await _repository.AddAsync(budget);

        await _repository.DeleteAsync(budget.Id);

        var result = await _repository.GetByIdAsync(budget.Id);
        result.Should().BeNull();
    }
}

