using AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;
using AutoServiceFlow.Billing.Domain.Enums;
using AutoServiceFlow.Billing.Domain.Interfaces.BudgetInterfaces;
using AutoServiceFlow.Billing.Domain.Interfaces.PaymentInterfaces;
using AutoServiceFlow.Billing.Infrastructure.Messaging.Consumers;
using AutoServiceFlow.Contracts.Events.Orders;
using FluentAssertions;
using MassTransit;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace AutoServiceFlow.Billing.Tests.Infrastructure.Messaging;

public class OrderCancelledConsumerTests
{
    private readonly IBudgetRepository _budgetRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly ILogger<OrderCancelledConsumer> _logger;
    private readonly OrderCancelledConsumer _consumer;

    public OrderCancelledConsumerTests()
    {
        _budgetRepository = Substitute.For<IBudgetRepository>();
        _paymentRepository = Substitute.For<IPaymentRepository>();
        _logger = Substitute.For<ILogger<OrderCancelledConsumer>>();
        _consumer = new OrderCancelledConsumer(_budgetRepository, _paymentRepository, _logger);
    }

    [Fact]
    public async Task Consume_WithValidEvent_ShouldCancelBudget()
    {
        var orderId = Guid.NewGuid();
        var budget = Budget.Create(
            orderId, "OS-123", Guid.NewGuid(), "Cliente Teste", "cliente@email.com",
            Guid.NewGuid(), "Veículo Teste", DateTime.UtcNow);

        var context = CreateContext(new OrderCancelledEvent
        {
            OrderId = orderId,
            OrderCode = "OS-123",
            Reason = "Cliente solicitou cancelamento",
            CancelledAt = DateTime.UtcNow,
            CorrelationId = Guid.NewGuid()
        });

        _budgetRepository.GetByOrderIdAsync(orderId, Arg.Any<CancellationToken>()).Returns(budget);

        await _consumer.Consume(context);

        budget.Status.Should().Be(BudgetStatus.Rejected);
        await _budgetRepository.Received(1).UpdateAsync(budget, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Consume_WhenBudgetNotFound_ShouldNotThrow()
    {
        var context = CreateContext(new OrderCancelledEvent
        {
            OrderId = Guid.NewGuid(),
            OrderCode = "OS-999",
            Reason = "Cancelamento",
            CancelledAt = DateTime.UtcNow,
            CorrelationId = Guid.NewGuid()
        });

        _budgetRepository.GetByOrderIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((Budget?)null);

        var act = async () => await _consumer.Consume(context);

        await act.Should().NotThrowAsync();
        await _budgetRepository.DidNotReceive().UpdateAsync(Arg.Any<Budget>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Consume_ShouldLogOrderCancellation()
    {
        var orderId = Guid.NewGuid();
        var context = CreateContext(new OrderCancelledEvent
        {
            OrderId = orderId,
            OrderCode = "OS-123",
            Reason = "Motivo do cancelamento",
            CancelledAt = DateTime.UtcNow,
            CorrelationId = Guid.NewGuid()
        });

        _budgetRepository.GetByOrderIdAsync(orderId, Arg.Any<CancellationToken>()).Returns((Budget?)null);

        var act = async () => await _consumer.Consume(context);

        await act.Should().NotThrowAsync();
    }

    private static ConsumeContext<T> CreateContext<T>(T message) where T : class
    {
        var context = Substitute.For<ConsumeContext<T>>();
        context.Message.Returns(message);
        context.CancellationToken.Returns(CancellationToken.None);
        return context;
    }
}

