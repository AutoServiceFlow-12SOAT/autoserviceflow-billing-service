using AutoServiceFlow.Billing.Domain.Interfaces.BudgetInterfaces;
using AutoServiceFlow.Billing.Domain.Interfaces.PaymentInterfaces;
using AutoServiceFlow.Contracts.Events.Orders;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace AutoServiceFlow.Billing.Infrastructure.Messaging.Consumers;

public class OrderCancelledConsumer : IConsumer<OrderCancelledEvent>
{
    private readonly IBudgetRepository _budgetRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly ILogger<OrderCancelledConsumer> _logger;

    public OrderCancelledConsumer(
        IBudgetRepository budgetRepository,
        IPaymentRepository paymentRepository,
        ILogger<OrderCancelledConsumer> logger)
    {
        _budgetRepository = budgetRepository;
        _paymentRepository = paymentRepository;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<OrderCancelledEvent> context)
    {
        var @event = context.Message;
        _logger.LogInformation("Recebido OrderCancelledEvent para Order {OrderId}", @event.OrderId);

        var budget = await _budgetRepository.GetByOrderIdAsync(@event.OrderId);
        if (budget is not null)
        {
            budget.Reject(DateTime.UtcNow, @event.Reason);
            await _budgetRepository.UpdateAsync(budget);
            _logger.LogInformation("Orçamento {BudgetId} cancelado", budget.Id);
        }

        _logger.LogInformation("Order {OrderId} cancelada processada", @event.OrderId);
    }
}
