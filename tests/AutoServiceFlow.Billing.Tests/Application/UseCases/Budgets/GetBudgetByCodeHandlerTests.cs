using AutoServiceFlow.Billing.Application.UseCases.Budgets.Queries.GetByCode;
using AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;
using AutoServiceFlow.Billing.Domain.Interfaces.BudgetInterfaces;
using FluentAssertions;
using NSubstitute;

namespace AutoServiceFlow.Billing.Tests.Application.UseCases.Budgets;

public class GetBudgetByCodeHandlerTests
{
    private readonly IBudgetRepository _budgetRepository;
    private readonly GetBudgetByCodeHandler _handler;

    public GetBudgetByCodeHandlerTests()
    {
        _budgetRepository = Substitute.For<IBudgetRepository>();
        _handler = new GetBudgetByCodeHandler(_budgetRepository);
    }

    [Fact]
    public async Task Handle_ExistingBudget_ShouldReturnBudget()
    {
        var budget = Budget.Create(
            Guid.NewGuid(), "OS-001", Guid.NewGuid(), "João", "joao@email.com",
            Guid.NewGuid(), "Carro", DateTime.UtcNow);

        _budgetRepository.GetByCodeAsync(budget.Code.Value, Arg.Any<CancellationToken>())
            .Returns(budget);

        var result = await _handler.Handle(
            new GetBudgetByCodeQuery(budget.Code.Value),
            CancellationToken.None);

        result.Should().NotBeNull();
        result.Code.Should().Be(budget.Code.Value);
    }

    [Fact]
    public async Task Handle_NonExistingCode_ShouldThrowException()
    {
        _budgetRepository.GetByCodeAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns((Budget?)null);

        var act = async () => await _handler.Handle(
            new GetBudgetByCodeQuery("INVALID-CODE"),
            CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage("*não encontrado*");
    }
}
