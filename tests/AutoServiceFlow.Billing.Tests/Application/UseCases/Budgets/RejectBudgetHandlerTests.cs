using AutoServiceFlow.Billing.Application.UseCases.Budgets.Commands.Reject;
using AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;
using AutoServiceFlow.Billing.Domain.Interfaces;
using AutoServiceFlow.Billing.Domain.Interfaces.BudgetInterfaces;
using FluentAssertions;
using MassTransit;
using NSubstitute;

namespace AutoServiceFlow.Billing.Tests.Application.UseCases.Budgets;

public class RejectBudgetHandlerTests
{
    private readonly IBudgetRepository _budgetRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly RejectBudgetHandler _handler;

    public RejectBudgetHandlerTests()
    {
        _budgetRepository = Substitute.For<IBudgetRepository>();
        _unitOfWork = Substitute.For<IUnitOfWork>();
        _publishEndpoint = Substitute.For<IPublishEndpoint>();
        _unitOfWork.ExecuteAsync(Arg.Any<Func<CancellationToken, Task>>(), Arg.Any<CancellationToken>())
            .Returns(callInfo =>
            {
                var func = callInfo.Arg<Func<CancellationToken, Task>>();
                return func(CancellationToken.None);
            });
        _handler = new RejectBudgetHandler(_budgetRepository, _unitOfWork, _publishEndpoint);
    }

    [Fact]
    public async Task Handle_ValidRequest_ShouldRejectBudget()
    {
        var budget = Budget.Create(
            Guid.NewGuid(), "OS-001", Guid.NewGuid(), "Fernando", "fernando@email.com",
            Guid.NewGuid(), "Carro", DateTime.UtcNow);

        _budgetRepository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns(budget);

        var result = await _handler.Handle(
            new RejectBudgetCommand(budget.Id, "Preço muito alto"),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        await _budgetRepository.Received(1).UpdateAsync(Arg.Any<Budget>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_BudgetNotFound_ShouldThrowException()
    {
        _budgetRepository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns((Budget?)null);

        var act = async () => await _handler.Handle(
            new RejectBudgetCommand(Guid.NewGuid(), "Motivo"),
            CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage("*não encontrado*");
    }
}
