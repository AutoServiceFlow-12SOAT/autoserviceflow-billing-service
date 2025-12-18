using AutoServiceFlow.Billing.Application.Contracts.DTOs.BudgetDTOs;
using AutoServiceFlow.Billing.Application.UseCases.Budgets.Commands.AddItem;
using AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;
using AutoServiceFlow.Billing.Domain.Interfaces;
using AutoServiceFlow.Billing.Domain.Interfaces.BudgetInterfaces;
using FluentAssertions;
using NSubstitute;

namespace AutoServiceFlow.Billing.Tests.Application.UseCases.Budgets;

public class AddBudgetItemHandlerTests
{
    private readonly IBudgetRepository _budgetRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly AddBudgetItemHandler _handler;

    public AddBudgetItemHandlerTests()
    {
        _budgetRepository = Substitute.For<IBudgetRepository>();
        _unitOfWork = Substitute.For<IUnitOfWork>();
        _unitOfWork.ExecuteAsync(Arg.Any<Func<CancellationToken, Task>>(), Arg.Any<CancellationToken>())
            .Returns(callInfo =>
            {
                var func = callInfo.Arg<Func<CancellationToken, Task>>();
                return func(CancellationToken.None);
            });
        _handler = new AddBudgetItemHandler(_budgetRepository, _unitOfWork);
    }

    [Fact]
    public async Task Handle_ValidServiceItem_ShouldAddItem()
    {
        var budget = CreateValidBudget();
        var item = new AddBudgetItemDTO("Service", "Troca de Óleo", "Óleo 5W30", 1, 80m);

        _budgetRepository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns(budget);

        var result = await _handler.Handle(
            new AddBudgetItemCommand(budget.Id, item),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.TotalAmount.Should().Be(80m);
        await _budgetRepository.Received(1).UpdateAsync(Arg.Any<Budget>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_ValidPartItem_ShouldAddItem()
    {
        var budget = CreateValidBudget();
        var item = new AddBudgetItemDTO("Part", "Filtro de Óleo", "Original", 2, 35m);

        _budgetRepository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns(budget);

        var result = await _handler.Handle(
            new AddBudgetItemCommand(budget.Id, item),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.TotalAmount.Should().Be(70m);
    }

    [Fact]
    public async Task Handle_BudgetNotFound_ShouldThrowException()
    {
        _budgetRepository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns((Budget?)null);

        var act = async () => await _handler.Handle(
            new AddBudgetItemCommand(Guid.NewGuid(), new AddBudgetItemDTO("Service", "Teste", "", 1, 50m)),
            CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage("*não encontrado*");
    }

    private static Budget CreateValidBudget() => Budget.Create(
        Guid.NewGuid(), "OS-001", Guid.NewGuid(), "João", "joao@email.com",
        Guid.NewGuid(), "Carro", DateTime.UtcNow);
}
