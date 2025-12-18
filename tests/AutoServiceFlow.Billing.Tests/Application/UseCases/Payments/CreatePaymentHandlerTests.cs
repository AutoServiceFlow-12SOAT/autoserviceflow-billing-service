using AutoServiceFlow.Billing.Application.Contracts.DTOs.PaymentDTOs;
using AutoServiceFlow.Billing.Application.UseCases.Payments.Commands.Create;
using AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;
using AutoServiceFlow.Billing.Domain.Entities.PaymentEntities;
using AutoServiceFlow.Billing.Domain.Interfaces;
using AutoServiceFlow.Billing.Domain.Interfaces.BudgetInterfaces;
using AutoServiceFlow.Billing.Domain.Interfaces.PaymentInterfaces;
using FluentAssertions;
using NSubstitute;

namespace AutoServiceFlow.Billing.Tests.Application.UseCases.Payments;

public class CreatePaymentHandlerTests
{
    private readonly IBudgetRepository _budgetRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly CreatePaymentHandler _handler;

    public CreatePaymentHandlerTests()
    {
        _budgetRepository = Substitute.For<IBudgetRepository>();
        _paymentRepository = Substitute.For<IPaymentRepository>();
        _unitOfWork = Substitute.For<IUnitOfWork>();
        _unitOfWork.ExecuteAsync(Arg.Any<Func<CancellationToken, Task>>(), Arg.Any<CancellationToken>())
            .Returns(callInfo =>
            {
                var func = callInfo.Arg<Func<CancellationToken, Task>>();
                return func(CancellationToken.None);
            });
        _handler = new CreatePaymentHandler(_budgetRepository, _paymentRepository, _unitOfWork);
    }

    [Fact]
    public async Task Handle_ApprovedBudget_ShouldCreatePayment()
    {
        var budget = CreateApprovedBudget();
        var request = new PaymentRequestDTO(budget.Id, "Pix");

        _budgetRepository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns(budget);
        _paymentRepository.GetByBudgetIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((Payment?)null);

        var result = await _handler.Handle(new CreatePaymentCommand(request), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Method.Should().Be("Pix");
        await _paymentRepository.Received(1).AddAsync(Arg.Any<Payment>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_BudgetNotFound_ShouldThrowException()
    {
        var request = new PaymentRequestDTO(Guid.NewGuid(), "Pix");
        _budgetRepository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((Budget?)null);

        var act = async () => await _handler.Handle(new CreatePaymentCommand(request), CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task Handle_BudgetNotApproved_ShouldThrowException()
    {
        var budget = CreatePendingBudget();
        var request = new PaymentRequestDTO(budget.Id, "Pix");
        _budgetRepository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns(budget);

        var act = async () => await _handler.Handle(new CreatePaymentCommand(request), CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*aprovados*");
    }

    [Fact]
    public async Task Handle_PaymentAlreadyExists_ShouldThrowException()
    {
        var budget = CreateApprovedBudget();
        var existingPayment = Payment.Create(budget.Id, "ORC-001", Guid.NewGuid(), "OS-001",
            Guid.NewGuid(), "João", 100, AutoServiceFlow.Billing.Domain.Enums.PaymentMethod.Pix, DateTime.UtcNow);
        var request = new PaymentRequestDTO(budget.Id, "Pix");

        _budgetRepository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns(budget);
        _paymentRepository.GetByBudgetIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns(existingPayment);

        var act = async () => await _handler.Handle(new CreatePaymentCommand(request), CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*já existe*");
    }

    private static Budget CreateApprovedBudget()
    {
        var budget = Budget.Create(Guid.NewGuid(), "OS-001", Guid.NewGuid(), "João", "joao@email.com",
            Guid.NewGuid(), "Carro", DateTime.UtcNow);
        budget.AddService("Serviço", "", 100);
        budget.Approve(DateTime.UtcNow);
        return budget;
    }

    private static Budget CreatePendingBudget() => Budget.Create(
        Guid.NewGuid(), "OS-001", Guid.NewGuid(), "João", "joao@email.com",
        Guid.NewGuid(), "Carro", DateTime.UtcNow);
}

