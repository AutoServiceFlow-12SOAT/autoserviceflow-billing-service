using AutoServiceFlow.Billing.Application.UseCases.Budgets.Queries.GetByOrderId;
using AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;
using AutoServiceFlow.Billing.Domain.Interfaces.BudgetInterfaces;
using FluentAssertions;
using NSubstitute;

namespace AutoServiceFlow.Billing.Tests.Application.UseCases.Budgets;

public class GetBudgetByOrderIdHandlerTests
{
    private readonly IBudgetRepository _budgetRepository;
    private readonly GetBudgetByOrderIdHandler _handler;

    public GetBudgetByOrderIdHandlerTests()
    {
        _budgetRepository = Substitute.For<IBudgetRepository>();
        _handler = new GetBudgetByOrderIdHandler(_budgetRepository);
    }

    [Fact]
    public async Task Handle_ExistingBudget_ShouldReturnBudget()
    {
        var orderId = Guid.NewGuid();
        var budget = Budget.Create(
            orderId, "OS-001", Guid.NewGuid(), "João", "joao@email.com",
            Guid.NewGuid(), "Carro", DateTime.UtcNow);

        _budgetRepository.GetByOrderIdAsync(orderId, Arg.Any<CancellationToken>())
            .Returns(budget);

        var result = await _handler.Handle(
            new GetBudgetByOrderIdQuery(orderId),
            CancellationToken.None);

        result.Should().NotBeNull();
        result.OrderId.Should().Be(orderId);
    }

    [Fact]
    public async Task Handle_NonExistingOrderId_ShouldThrowException()
    {
        _budgetRepository.GetByOrderIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns((Budget?)null);

        var act = async () => await _handler.Handle(
            new GetBudgetByOrderIdQuery(Guid.NewGuid()),
            CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage("*não encontrado*");
    }
}
