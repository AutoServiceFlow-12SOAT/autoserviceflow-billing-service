using AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;
using AutoServiceFlow.Billing.Domain.Interfaces.BudgetInterfaces;
using AutoServiceFlow.Billing.Infrastructure.Messaging.Consumers;
using AutoServiceFlow.Contracts.Events.Budgets;
using AutoServiceFlow.Contracts.Events.Orders;
using FluentAssertions;
using MassTransit;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace AutoServiceFlow.Billing.Tests.Infrastructure.Messaging;

public class OrderCreatedConsumerTests
{
    private readonly IBudgetRepository _budgetRepository;
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILogger<OrderCreatedConsumer> _logger;
    private readonly OrderCreatedConsumer _consumer;

    public OrderCreatedConsumerTests()
    {
        _budgetRepository = Substitute.For<IBudgetRepository>();
        _publishEndpoint = Substitute.For<IPublishEndpoint>();
        _logger = Substitute.For<ILogger<OrderCreatedConsumer>>();
        _consumer = new OrderCreatedConsumer(_budgetRepository, _publishEndpoint, _logger);
    }

    [Fact]
    public async Task Consume_WithValidEvent_ShouldCreateBudgetAndPublishEvent()
    {
        var orderId = Guid.NewGuid();
        var context = CreateContext(new OrderCreatedEvent
        {
            OrderId = orderId,
            OrderCode = "OS-123",
            ClientId = Guid.NewGuid(),
            ClientName = "Maria Santos",
            ClientEmail = "maria@email.com",
            VehicleId = Guid.NewGuid(),
            VehiclePlate = "ABC-1234",
            VehicleDescription = "Honda Civic 2020",
            Services = new List<OrderServiceItemEvent>
            {
                new() { ServiceId = Guid.NewGuid(), ServiceName = "Troca de óleo", Price = 150m }
            },
            Parts = new List<OrderPartItemEvent>
            {
                new() { PartId = Guid.NewGuid(), PartName = "Filtro de óleo", Quantity = 1, UnitPrice = 45m }
            },
            EstimatedTotal = 195m,
            CreatedAt = DateTime.UtcNow,
            CorrelationId = Guid.NewGuid()
        });

        _budgetRepository.GetByOrderIdAsync(orderId, Arg.Any<CancellationToken>()).Returns((Budget?)null);

        await _consumer.Consume(context);

        await _budgetRepository.Received(1).AddAsync(Arg.Any<Budget>(), Arg.Any<CancellationToken>());
        await _publishEndpoint.Received(1).Publish(Arg.Any<BudgetGeneratedEvent>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Consume_WhenBudgetAlreadyExists_ShouldNotCreateNew()
    {
        var orderId = Guid.NewGuid();
        var existingBudget = Budget.Create(
            orderId, "OS-123", Guid.NewGuid(), "Cliente", "cliente@email.com",
            Guid.NewGuid(), "Veículo", DateTime.UtcNow);

        var context = CreateContext(new OrderCreatedEvent
        {
            OrderId = orderId,
            OrderCode = "OS-123",
            CorrelationId = Guid.NewGuid()
        });

        _budgetRepository.GetByOrderIdAsync(orderId, Arg.Any<CancellationToken>()).Returns(existingBudget);

        await _consumer.Consume(context);

        await _budgetRepository.DidNotReceive().AddAsync(Arg.Any<Budget>(), Arg.Any<CancellationToken>());
        await _publishEndpoint.DidNotReceive().Publish(Arg.Any<BudgetGeneratedEvent>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Consume_WithMultipleServicesAndParts_ShouldAddAllItems()
    {
        var orderId = Guid.NewGuid();
        var context = CreateContext(new OrderCreatedEvent
        {
            OrderId = orderId,
            OrderCode = "OS-456",
            ClientId = Guid.NewGuid(),
            ClientName = "João Pereira",
            ClientEmail = "joao@email.com",
            VehicleId = Guid.NewGuid(),
            VehiclePlate = "XYZ-9876",
            VehicleDescription = "Toyota Corolla 2021",
            Services = new List<OrderServiceItemEvent>
            {
                new() { ServiceId = Guid.NewGuid(), ServiceName = "Alinhamento", Price = 80m },
                new() { ServiceId = Guid.NewGuid(), ServiceName = "Balanceamento", Price = 60m }
            },
            Parts = new List<OrderPartItemEvent>
            {
                new() { PartId = Guid.NewGuid(), PartName = "Pneu", Quantity = 4, UnitPrice = 350m },
                new() { PartId = Guid.NewGuid(), PartName = "Válvula", Quantity = 4, UnitPrice = 15m }
            },
            EstimatedTotal = 1600m,
            CreatedAt = DateTime.UtcNow,
            CorrelationId = Guid.NewGuid()
        });

        _budgetRepository.GetByOrderIdAsync(orderId, Arg.Any<CancellationToken>()).Returns((Budget?)null);

        Budget? capturedBudget = null;
        await _budgetRepository.AddAsync(Arg.Do<Budget>(b => capturedBudget = b), Arg.Any<CancellationToken>());

        await _consumer.Consume(context);

        capturedBudget.Should().NotBeNull();
        capturedBudget!.Items.Should().HaveCount(4);
    }

    private static ConsumeContext<T> CreateContext<T>(T message) where T : class
    {
        var context = Substitute.For<ConsumeContext<T>>();
        context.Message.Returns(message);
        context.CancellationToken.Returns(CancellationToken.None);
        return context;
    }
}

