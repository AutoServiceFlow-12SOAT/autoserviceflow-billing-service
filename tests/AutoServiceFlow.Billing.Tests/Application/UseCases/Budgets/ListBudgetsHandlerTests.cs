using AutoServiceFlow.Billing.Application.UseCases.Budgets.Queries.List;
using AutoServiceFlow.Billing.Domain.Enums;
using AutoServiceFlow.Billing.Domain.Interfaces.BudgetInterfaces;
using AutoServiceFlow.Billing.Domain.Projections.BudgetProjections;
using FluentAssertions;
using NSubstitute;

namespace AutoServiceFlow.Billing.Tests.Application.UseCases.Budgets;

public class ListBudgetsHandlerTests
{
    private readonly IBudgetRepository _budgetRepository;
    private readonly ListBudgetsHandler _handler;

    public ListBudgetsHandlerTests()
    {
        _budgetRepository = Substitute.For<IBudgetRepository>();
        _handler = new ListBudgetsHandler(_budgetRepository);
    }

    [Fact]
    public async Task Handle_WithBudgets_ShouldReturnList()
    {
        var budgets = new List<BudgetListItemSnapshot>
        {
            new(Guid.NewGuid(), "ORC-001", "OS-001", "João", "Carro", BudgetStatus.Pending, 100m, DateTime.UtcNow, DateTime.UtcNow.AddDays(7)),
            new(Guid.NewGuid(), "ORC-002", "OS-002", "Maria", "Moto", BudgetStatus.Approved, 200m, DateTime.UtcNow, DateTime.UtcNow.AddDays(7))
        };

        _budgetRepository.GetAllAsync(1, 10, Arg.Any<CancellationToken>())
            .Returns(budgets);
        _budgetRepository.CountAsync(Arg.Any<CancellationToken>())
            .Returns(2);

        var result = await _handler.Handle(
            new ListBudgetsQuery(1, 10),
            CancellationToken.None);

        result.Should().NotBeNull();
        result.Items.Should().HaveCount(2);
        result.TotalCount.Should().Be(2);
    }

    [Fact]
    public async Task Handle_EmptyList_ShouldReturnEmptyResult()
    {
        _budgetRepository.GetAllAsync(1, 10, Arg.Any<CancellationToken>())
            .Returns(Enumerable.Empty<BudgetListItemSnapshot>());
        _budgetRepository.CountAsync(Arg.Any<CancellationToken>())
            .Returns(0);

        var result = await _handler.Handle(
            new ListBudgetsQuery(1, 10),
            CancellationToken.None);

        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(0);
    }
}
