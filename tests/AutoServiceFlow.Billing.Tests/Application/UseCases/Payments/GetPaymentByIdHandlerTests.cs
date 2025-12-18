using AutoServiceFlow.Billing.Application.UseCases.Payments.Queries.GetById;
using AutoServiceFlow.Billing.Domain.Entities.PaymentEntities;
using AutoServiceFlow.Billing.Domain.Enums;
using AutoServiceFlow.Billing.Domain.Interfaces.PaymentInterfaces;
using FluentAssertions;
using NSubstitute;

namespace AutoServiceFlow.Billing.Tests.Application.UseCases.Payments;

public class GetPaymentByIdHandlerTests
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly GetPaymentByIdHandler _handler;

    public GetPaymentByIdHandlerTests()
    {
        _paymentRepository = Substitute.For<IPaymentRepository>();
        _handler = new GetPaymentByIdHandler(_paymentRepository);
    }

    [Fact]
    public async Task Handle_ExistingPayment_ShouldReturnPayment()
    {
        var payment = Payment.Create(
            Guid.NewGuid(), "ORC-001", Guid.NewGuid(), "OS-001",
            Guid.NewGuid(), "João", 150m, PaymentMethod.Pix, DateTime.UtcNow);

        _paymentRepository.GetByIdAsync(payment.Id, Arg.Any<CancellationToken>())
            .Returns(payment);

        var result = await _handler.Handle(
            new GetPaymentByIdQuery(payment.Id),
            CancellationToken.None);

        result.Should().NotBeNull();
        result.ClientName.Should().Be("João");
        result.Amount.Should().Be(150m);
    }

    [Fact]
    public async Task Handle_NonExistingPayment_ShouldThrowException()
    {
        _paymentRepository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns((Payment?)null);

        var act = async () => await _handler.Handle(
            new GetPaymentByIdQuery(Guid.NewGuid()),
            CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage("*não encontrado*");
    }
}
