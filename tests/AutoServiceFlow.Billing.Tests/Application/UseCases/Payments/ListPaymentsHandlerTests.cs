using AutoServiceFlow.Billing.Application.UseCases.Payments.Queries.List;
using AutoServiceFlow.Billing.Domain.Enums;
using AutoServiceFlow.Billing.Domain.Interfaces.PaymentInterfaces;
using AutoServiceFlow.Billing.Domain.Projections.PaymentProjections;
using FluentAssertions;
using NSubstitute;

namespace AutoServiceFlow.Billing.Tests.Application.UseCases.Payments;

public class ListPaymentsHandlerTests
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly ListPaymentsHandler _handler;

    public ListPaymentsHandlerTests()
    {
        _paymentRepository = Substitute.For<IPaymentRepository>();
        _handler = new ListPaymentsHandler(_paymentRepository);
    }

    [Fact]
    public async Task Handle_WithPayments_ShouldReturnList()
    {
        var payments = new List<PaymentListItemSnapshot>
        {
            new(Guid.NewGuid(), "PAG-001", "OS-001", "João", 100m, PaymentStatus.Pending, PaymentMethod.Pix, DateTime.UtcNow, null),
            new(Guid.NewGuid(), "PAG-002", "OS-002", "Maria", 200m, PaymentStatus.Approved, PaymentMethod.CreditCard, DateTime.UtcNow, DateTime.UtcNow)
        };

        _paymentRepository.GetAllAsync(1, 10, Arg.Any<CancellationToken>())
            .Returns(payments);
        _paymentRepository.CountAsync(Arg.Any<CancellationToken>())
            .Returns(2);

        var result = await _handler.Handle(
            new ListPaymentsQuery(1, 10),
            CancellationToken.None);

        result.Should().NotBeNull();
        result.Items.Should().HaveCount(2);
        result.TotalCount.Should().Be(2);
    }

    [Fact]
    public async Task Handle_EmptyList_ShouldReturnEmptyResult()
    {
        _paymentRepository.GetAllAsync(1, 10, Arg.Any<CancellationToken>())
            .Returns(Enumerable.Empty<PaymentListItemSnapshot>());
        _paymentRepository.CountAsync(Arg.Any<CancellationToken>())
            .Returns(0);

        var result = await _handler.Handle(
            new ListPaymentsQuery(1, 10),
            CancellationToken.None);

        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(0);
    }
}
