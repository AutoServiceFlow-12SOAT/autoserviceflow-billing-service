using AutoServiceFlow.Billing.Application.UseCases.Payments.Queries.GetByOrderId;
using AutoServiceFlow.Billing.Domain.Enums;
using AutoServiceFlow.Billing.Domain.Interfaces.PaymentInterfaces;
using AutoServiceFlow.Billing.Domain.Projections.PaymentProjections;
using FluentAssertions;
using NSubstitute;

namespace AutoServiceFlow.Billing.Tests.Application.UseCases.Payments;

public class GetPaymentsByOrderIdHandlerTests
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly GetPaymentsByOrderIdHandler _handler;

    public GetPaymentsByOrderIdHandlerTests()
    {
        _paymentRepository = Substitute.For<IPaymentRepository>();
        _handler = new GetPaymentsByOrderIdHandler(_paymentRepository);
    }

    [Fact]
    public async Task Handle_ExistingPayments_ShouldReturnList()
    {
        var orderId = Guid.NewGuid();
        var payments = new List<PaymentListItemSnapshot>
        {
            new(Guid.NewGuid(), "PAG-001", "OS-001", "João", 100m, PaymentStatus.Pending, PaymentMethod.Pix, DateTime.UtcNow, null)
        };

        _paymentRepository.GetByOrderIdAsync(orderId, 1, 10, Arg.Any<CancellationToken>())
            .Returns(payments);

        var result = await _handler.Handle(
            new GetPaymentsByOrderIdQuery(orderId, 1, 10),
            CancellationToken.None);

        result.Items.Should().HaveCount(1);
    }

    [Fact]
    public async Task Handle_NoPayments_ShouldReturnEmptyList()
    {
        var orderId = Guid.NewGuid();

        _paymentRepository.GetByOrderIdAsync(orderId, 1, 10, Arg.Any<CancellationToken>())
            .Returns(Enumerable.Empty<PaymentListItemSnapshot>());

        var result = await _handler.Handle(
            new GetPaymentsByOrderIdQuery(orderId, 1, 10),
            CancellationToken.None);

        result.Items.Should().BeEmpty();
    }
}
