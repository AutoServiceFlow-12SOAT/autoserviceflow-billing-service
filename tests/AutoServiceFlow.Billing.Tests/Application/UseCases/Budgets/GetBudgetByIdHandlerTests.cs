using AutoServiceFlow.Billing.Application.UseCases.Budgets.Queries.GetById;
using AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;
using AutoServiceFlow.Billing.Domain.Interfaces.BudgetInterfaces;
using FluentAssertions;
using NSubstitute;

namespace AutoServiceFlow.Billing.Tests.Application.UseCases.Budgets;

public class GetBudgetByIdHandlerTests
{
    private readonly IBudgetRepository _budgetRepository;
    private readonly GetBudgetByIdHandler _handler;

    public GetBudgetByIdHandlerTests()
    {
        _budgetRepository = Substitute.For<IBudgetRepository>();
        _handler = new GetBudgetByIdHandler(_budgetRepository);
    }

    [Fact]
    public async Task Handle_ExistingBudget_ShouldReturnBudget()
    {
        var budget = Budget.Create(
            Guid.NewGuid(), "OS-001", Guid.NewGuid(), "João", "joao@email.com",
            Guid.NewGuid(), "Carro", DateTime.UtcNow);

        _budgetRepository.GetByIdAsync(budget.Id, Arg.Any<CancellationToken>())
            .Returns(budget);

        var result = await _handler.Handle(
            new GetBudgetByIdQuery(budget.Id),
            CancellationToken.None);

        result.Should().NotBeNull();
        result.ClientName.Should().Be("João");
    }

    [Fact]
    public async Task Handle_NonExistingBudget_ShouldThrowException()
    {
        _budgetRepository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns((Budget?)null);

        var act = async () => await _handler.Handle(
            new GetBudgetByIdQuery(Guid.NewGuid()),
            CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage("*não encontrado*");
    }
}
