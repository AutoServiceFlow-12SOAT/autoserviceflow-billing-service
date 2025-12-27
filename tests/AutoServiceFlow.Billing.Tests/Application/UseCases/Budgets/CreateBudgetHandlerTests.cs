using AutoServiceFlow.Billing.Application.Contracts.Dtos.BudgetDtos;
using AutoServiceFlow.Billing.Application.Services;
using AutoServiceFlow.Billing.Application.UseCases.Budgets.Commands.Create;
using AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;
using AutoServiceFlow.Billing.Domain.Interfaces;
using AutoServiceFlow.Billing.Domain.Interfaces.BudgetInterfaces;
using FluentAssertions;
using NSubstitute;

namespace AutoServiceFlow.Billing.Tests.Application.UseCases.Budgets;

public class CreateBudgetHandlerTests
{
    private readonly IBudgetRepository _budgetRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;
    private readonly CreateBudgetHandler _handler;

    public CreateBudgetHandlerTests()
    {
        _budgetRepository = Substitute.For<IBudgetRepository>();
        _unitOfWork = Substitute.For<IUnitOfWork>();
        _auditService = Substitute.For<IAuditService>();
        _unitOfWork.ExecuteAsync(Arg.Any<Func<CancellationToken, Task>>(), Arg.Any<CancellationToken>())
            .Returns(callInfo =>
            {
                var func = callInfo.Arg<Func<CancellationToken, Task>>();
                return func(CancellationToken.None);
            });
        _handler = new CreateBudgetHandler(_budgetRepository, _unitOfWork, _auditService);
    }

    [Fact]
    public async Task Handle_ValidRequest_ShouldCreateBudget()
    {
        var request = new BudgetRequestDto(
            Guid.NewGuid(),
            "OS-001",
            Guid.NewGuid(),
            "João Silva",
            "joao@email.com",
            Guid.NewGuid(),
            "Toyota Corolla 2022");

        _budgetRepository.GetByOrderIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns((Budget?)null);

        var result = await _handler.Handle(new CreateBudgetCommand(request), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.ClientName.Should().Be("João Silva");
        await _budgetRepository.Received(1).AddAsync(Arg.Any<Budget>(), Arg.Any<CancellationToken>());
        await _auditService.Received(1).LogAsync(
            Arg.Is("Budget"),
            Arg.Any<string>(),
            Arg.Any<string>(),
            Arg.Any<string?>(),
            Arg.Any<string?>(),
            Arg.Any<decimal?>(),
            Arg.Any<string?>(),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_DuplicateOrder_ShouldThrowException()
    {
        var orderId = Guid.NewGuid();
        var request = new BudgetRequestDto(
            orderId,
            "OS-001",
            Guid.NewGuid(),
            "João",
            "joao@email.com",
            Guid.NewGuid(),
            "Carro");

        var existingBudget = Budget.Create(
            orderId, "OS-001", Guid.NewGuid(), "Outro", "outro@email.com",
            Guid.NewGuid(), "Outro carro", DateTime.UtcNow);

        _budgetRepository.GetByOrderIdAsync(orderId, Arg.Any<CancellationToken>())
            .Returns(existingBudget);

        var act = async () => await _handler.Handle(new CreateBudgetCommand(request), CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*já existe*");
    }
}
