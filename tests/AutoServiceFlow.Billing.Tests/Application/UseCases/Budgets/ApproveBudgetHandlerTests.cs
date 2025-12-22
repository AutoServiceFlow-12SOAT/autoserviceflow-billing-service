using AutoServiceFlow.Billing.Application.Services;
using AutoServiceFlow.Billing.Application.UseCases.Budgets.Commands.Approve;
using AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;
using AutoServiceFlow.Billing.Domain.Entities.PaymentEntities;
using AutoServiceFlow.Billing.Domain.Interfaces;
using AutoServiceFlow.Billing.Domain.Interfaces.BudgetInterfaces;
using AutoServiceFlow.Billing.Domain.Interfaces.PaymentInterfaces;
using FluentAssertions;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace AutoServiceFlow.Billing.Tests.Application.UseCases.Budgets;

public class ApproveBudgetHandlerTests
{
    private readonly IBudgetRepository _budgetRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly IMercadoPagoService _mercadoPagoService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<ApproveBudgetHandler> _logger;
    private readonly ApproveBudgetHandler _handler;

    public ApproveBudgetHandlerTests()
    {
        _budgetRepository = Substitute.For<IBudgetRepository>();
        _paymentRepository = Substitute.For<IPaymentRepository>();
        _unitOfWork = Substitute.For<IUnitOfWork>();
        _auditService = Substitute.For<IAuditService>();
        _publishEndpoint = Substitute.For<IPublishEndpoint>();
        _mercadoPagoService = Substitute.For<IMercadoPagoService>();
        _configuration = Substitute.For<IConfiguration>();
        _logger = Substitute.For<ILogger<ApproveBudgetHandler>>();
        
        _unitOfWork.ExecuteAsync(Arg.Any<Func<CancellationToken, Task>>(), Arg.Any<CancellationToken>())
            .Returns(callInfo =>
            {
                var func = callInfo.Arg<Func<CancellationToken, Task>>();
                return func(CancellationToken.None);
            });

        _mercadoPagoService.CreatePaymentAsync(Arg.Any<MercadoPagoPaymentRequest>(), Arg.Any<CancellationToken>())
            .Returns(new MercadoPagoPaymentResult(
                Success: true,
                PaymentId: "MP-12345",
                Status: "pending",
                PaymentUrl: "https://mercadopago.com/checkout/12345",
                QrCode: null,
                QrCodeBase64: null,
                TicketUrl: null,
                ErrorMessage: null));

        _handler = new ApproveBudgetHandler(
            _budgetRepository, 
            _paymentRepository, 
            _unitOfWork, 
            _auditService, 
            _publishEndpoint,
            _mercadoPagoService,
            _configuration,
            _logger);
    }

    [Fact]
    public async Task Handle_ValidBudget_ShouldApproveAndCreatePayment()
    {
        var budgetId = Guid.NewGuid();
        var budget = Budget.Create(
            Guid.NewGuid(), "OS-001", Guid.NewGuid(), "Fernando", "fernando@email.com",
            Guid.NewGuid(), "Carro", DateTime.UtcNow);
        budget.AddService("Troca de Óleo", "", 100);

        _budgetRepository.GetByIdAsync(budgetId, Arg.Any<CancellationToken>())
            .Returns(budget);

        var result = await _handler.Handle(
            new ApproveBudgetCommand(budgetId, "Pix"),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Method.Should().Be("Pix");
        result.Value.ExternalId.Should().Be("MP-12345");
        await _paymentRepository.Received(1).AddAsync(Arg.Any<Payment>(), Arg.Any<CancellationToken>());
        await _mercadoPagoService.Received(1).CreatePaymentAsync(Arg.Any<MercadoPagoPaymentRequest>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_BudgetNotFound_ShouldThrowException()
    {
        _budgetRepository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns((Budget?)null);

        var act = async () => await _handler.Handle(
            new ApproveBudgetCommand(Guid.NewGuid(), "Pix"),
            CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage("*não encontrado*");
    }

    [Fact]
    public async Task Handle_MercadoPagoFailure_ShouldStillCreatePaymentWithoutExternalId()
    {
        var budgetId = Guid.NewGuid();
        var budget = Budget.Create(
            Guid.NewGuid(), "OS-001", Guid.NewGuid(), "Fernando", "fernando@email.com",
            Guid.NewGuid(), "Carro", DateTime.UtcNow);
        budget.AddService("Troca de Óleo", "", 100);

        _budgetRepository.GetByIdAsync(budgetId, Arg.Any<CancellationToken>())
            .Returns(budget);

        _mercadoPagoService.CreatePaymentAsync(Arg.Any<MercadoPagoPaymentRequest>(), Arg.Any<CancellationToken>())
            .Returns(new MercadoPagoPaymentResult(
                Success: false,
                PaymentId: null,
                Status: null,
                PaymentUrl: null,
                QrCode: null,
                QrCodeBase64: null,
                TicketUrl: null,
                ErrorMessage: "API Error"));

        var result = await _handler.Handle(
            new ApproveBudgetCommand(budgetId, "Pix"),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.ExternalId.Should().BeNull();
        await _paymentRepository.Received(1).AddAsync(Arg.Any<Payment>(), Arg.Any<CancellationToken>());
    }
}
