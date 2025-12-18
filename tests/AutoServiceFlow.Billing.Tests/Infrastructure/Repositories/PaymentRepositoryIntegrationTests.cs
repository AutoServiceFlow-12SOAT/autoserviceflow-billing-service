using AutoServiceFlow.Billing.Domain.Entities.PaymentEntities;
using AutoServiceFlow.Billing.Domain.Enums;
using AutoServiceFlow.Billing.Infrastructure.Persistence.MongoDB.Context;
using AutoServiceFlow.Billing.Infrastructure.Persistence.MongoDB.Repositories.PaymentRepositories;
using FluentAssertions;
using Testcontainers.MongoDb;

namespace AutoServiceFlow.Billing.Tests.Infrastructure.Repositories;

public class PaymentRepositoryIntegrationTests : IAsyncLifetime
{
    private readonly MongoDbContainer _mongoContainer = new MongoDbBuilder().Build();
    private MongoDbContext _context = null!;
    private PaymentRepository _repository = null!;

    public async Task InitializeAsync()
    {
        await _mongoContainer.StartAsync();
        _context = new MongoDbContext(_mongoContainer.GetConnectionString(), "test_billing");
        _repository = new PaymentRepository(_context);
    }

    public async Task DisposeAsync()
    {
        await _mongoContainer.DisposeAsync();
    }

    private static Payment CreateTestPayment()
    {
        return Payment.Create(
            Guid.NewGuid(),
            $"BDG-{Guid.NewGuid():N}".Substring(0, 12),
            Guid.NewGuid(),
            $"ORD-{Guid.NewGuid():N}".Substring(0, 12),
            Guid.NewGuid(),
            "Cliente Teste",
            500m,
            PaymentMethod.CreditCard,
            DateTime.UtcNow
        );
    }

    [Fact]
    public async Task AddAsync_ShouldInsertPayment()
    {
        var payment = CreateTestPayment();

        await _repository.AddAsync(payment);

        var retrieved = await _repository.GetByIdAsync(payment.Id);
        retrieved.Should().NotBeNull();
        retrieved!.Id.Should().Be(payment.Id);
    }

    [Fact]
    public async Task GetByIdAsync_WhenNotExists_ShouldReturnNull()
    {
        var result = await _repository.GetByIdAsync(Guid.NewGuid());

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByExternalIdAsync_ShouldReturnPayment()
    {
        var payment = CreateTestPayment();
        payment.SetExternalPaymentInfo("EXT-12345", "https://payment.url");
        await _repository.AddAsync(payment);

        var result = await _repository.GetByExternalIdAsync("EXT-12345");

        result.Should().NotBeNull();
        result!.ExternalId!.Value.Should().Be("EXT-12345");
    }

    [Fact]
    public async Task GetByOrderIdAsync_ShouldReturnPaginatedList()
    {
        var orderId = Guid.NewGuid();
        var payment = Payment.Create(
            Guid.NewGuid(),
            $"BDG-{Guid.NewGuid():N}".Substring(0, 12),
            orderId,
            "ORD-SPECIFIC",
            Guid.NewGuid(),
            "Cliente",
            100m,
            PaymentMethod.Pix,
            DateTime.UtcNow
        );
        await _repository.AddAsync(payment);

        var result = await _repository.GetByOrderIdAsync(orderId, 1, 10);

        result.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnPaginatedList()
    {
        for (int i = 0; i < 5; i++)
        {
            await _repository.AddAsync(CreateTestPayment());
        }

        var result = await _repository.GetAllAsync(1, 3);

        result.Should().HaveCount(3);
    }

    [Fact]
    public async Task GetByBudgetIdAsync_ShouldReturnPayment()
    {
        var budgetId = Guid.NewGuid();
        var payment = Payment.Create(
            budgetId,
            $"BDG-{Guid.NewGuid():N}".Substring(0, 12),
            Guid.NewGuid(),
            "ORD-BUDGET",
            Guid.NewGuid(),
            "Cliente",
            200m,
            PaymentMethod.BankSlip,
            DateTime.UtcNow
        );
        await _repository.AddAsync(payment);

        var result = await _repository.GetByBudgetIdAsync(budgetId);

        result.Should().NotBeNull();
        result!.BudgetId.Should().Be(budgetId);
    }

    [Fact]
    public async Task GetByStatusAsync_ShouldReturnFilteredList()
    {
        await _repository.AddAsync(CreateTestPayment());

        var result = await _repository.GetByStatusAsync(PaymentStatus.Pending, 1, 10);

        result.Should().NotBeEmpty();
        result.All(p => p.Status == PaymentStatus.Pending).Should().BeTrue();
    }

    [Fact]
    public async Task CountAsync_ShouldReturnCorrectCount()
    {
        var initialCount = await _repository.CountAsync();

        await _repository.AddAsync(CreateTestPayment());
        await _repository.AddAsync(CreateTestPayment());

        var newCount = await _repository.CountAsync();

        newCount.Should().Be(initialCount + 2);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyPayment()
    {
        var payment = CreateTestPayment();
        await _repository.AddAsync(payment);

        payment.SetExternalPaymentInfo("EXT-UPDATED", "https://updated.url");
        await _repository.UpdateAsync(payment);

        var updated = await _repository.GetByIdAsync(payment.Id);
        updated!.ExternalId!.Value.Should().Be("EXT-UPDATED");
    }
}
