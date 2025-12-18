using AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;
using AutoServiceFlow.Billing.Domain.Interfaces.BudgetInterfaces;
using AutoServiceFlow.Billing.Domain.ValueObjects.Common;
using AutoServiceFlow.Contracts.Events.Budgets;
using AutoServiceFlow.Contracts.Events.Orders;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace AutoServiceFlow.Billing.Infrastructure.Messaging.Consumers;

public class OrderCreatedConsumer : IConsumer<OrderCreatedEvent>
{
    private readonly IBudgetRepository _budgetRepository;
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILogger<OrderCreatedConsumer> _logger;

    public OrderCreatedConsumer(
        IBudgetRepository budgetRepository,
        IPublishEndpoint publishEndpoint,
        ILogger<OrderCreatedConsumer> logger)
    {
        _budgetRepository = budgetRepository;
        _publishEndpoint = publishEndpoint;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
    {
        var @event = context.Message;
        _logger.LogInformation("Recebido OrderCreatedEvent para Order {OrderId}", @event.OrderId);

        var existingBudget = await _budgetRepository.GetByOrderIdAsync(@event.OrderId);
        if (existingBudget is not null)
        {
            _logger.LogWarning("Orçamento já existe para Order {OrderId}", @event.OrderId);
            return;
        }

        var budget = Budget.Create(
            @event.OrderId,
            @event.OrderCode,
            @event.ClientId,
            @event.ClientName,
            @event.ClientEmail,
            @event.VehicleId,
            @event.VehicleDescription,
            DateTime.UtcNow);

        foreach (var service in @event.Services)
        {
            budget.AddItem(BudgetItem.CreateService(
                service.ServiceName,
                service.ServiceName,
                Money.FromPositive(service.Price)));
        }

        foreach (var part in @event.Parts)
        {
            budget.AddItem(BudgetItem.CreatePart(
                part.PartName,
                part.PartName,
                part.Quantity,
                Money.FromPositive(part.UnitPrice)));
        }

        await _budgetRepository.AddAsync(budget);

        await _publishEndpoint.Publish(new BudgetGeneratedEvent
        {
            BudgetId = budget.Id,
            BudgetCode = budget.Code.Value,
            OrderId = budget.OrderId,
            OrderCode = @event.OrderCode,
            TotalValue = budget.TotalAmount.Amount,
            Items = budget.Items.Select(i => new BudgetItemEvent
            {
                Description = i.Description,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice.Amount,
                TotalPrice = i.TotalPrice.Amount
            }).ToList(),
            CreatedAt = budget.CreatedAt,
            ExpiresAt = budget.ExpiresAt,
            CorrelationId = @event.CorrelationId
        });

        _logger.LogInformation("Orçamento {BudgetId} gerado para Order {OrderId}", budget.Id, @event.OrderId);
    }
}
