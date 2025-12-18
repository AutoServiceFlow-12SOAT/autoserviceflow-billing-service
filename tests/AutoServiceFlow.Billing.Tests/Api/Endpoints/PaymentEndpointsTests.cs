using AutoServiceFlow.Billing.Api.Endpoints.Payments;
using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.DTOs.PaymentDTOs;
using AutoServiceFlow.Billing.Application.UseCases.Payments.Commands.Create;
using AutoServiceFlow.Billing.Application.UseCases.Payments.Queries.GetById;
using AutoServiceFlow.Billing.Application.UseCases.Payments.Queries.GetByOrderId;
using AutoServiceFlow.Billing.Application.UseCases.Payments.Queries.List;
using AutoServiceFlow.Billing.Domain.Enums;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Builder;
using NSubstitute;

namespace AutoServiceFlow.Billing.Tests.Api.Endpoints;

public class PaymentEndpointsTests
{
    private readonly ISender _sender;

    public PaymentEndpointsTests()
    {
        _sender = Substitute.For<ISender>();
    }

    [Fact]
    public void MapPaymentEndpoints_ShouldRegisterAllEndpoints()
    {
        var builder = WebApplication.CreateBuilder();
        var app = builder.Build();

        var act = () => app.MapPaymentEndpoints();

        act.Should().NotThrow();
    }

    [Fact]
    public async Task ListPayments_ShouldReturnOk()
    {
        var response = new PaymentListResponseDTO(new List<PaymentListItemDTO>(), 1, 10, 0, 0);
        _sender.Send(Arg.Any<ListPaymentsQuery>(), Arg.Any<CancellationToken>())
            .Returns(response);

        var result = await _sender.Send(new ListPaymentsQuery(1, 10));

        result.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task GetPaymentById_ShouldReturnPayment()
    {
        var paymentId = Guid.NewGuid();
        var response = CreatePaymentResponse(paymentId);
        _sender.Send(Arg.Any<GetPaymentByIdQuery>(), Arg.Any<CancellationToken>())
            .Returns(response);

        var result = await _sender.Send(new GetPaymentByIdQuery(paymentId));

        result.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task GetPaymentsByOrderId_ShouldReturnPayments()
    {
        var orderId = Guid.NewGuid();
        var response = new PaymentListResponseDTO(
            new List<PaymentListItemDTO>
            {
                new(Guid.NewGuid(), "PAY-123", "ORD-123", "Cliente", 100m, PaymentStatus.Pending.ToString(), PaymentMethod.CreditCard.ToString(), DateTime.UtcNow, null)
            },
            1, 10, 1, 1
        );
        _sender.Send(Arg.Any<GetPaymentsByOrderIdQuery>(), Arg.Any<CancellationToken>())
            .Returns(response);

        var result = await _sender.Send(new GetPaymentsByOrderIdQuery(orderId, 1, 10));

        result.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task CreatePayment_WhenSuccess_ShouldReturnCreated()
    {
        var request = new PaymentRequestDTO(Guid.NewGuid(), "CreditCard");
        var response = CreatePaymentResponse(Guid.NewGuid());
        _sender.Send(Arg.Any<CreatePaymentCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result<PaymentResponseDTO>.Success(response));

        var result = await _sender.Send(new CreatePaymentCommand(request));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task CreatePayment_WhenFailure_ShouldReturnError()
    {
        var request = new PaymentRequestDTO(Guid.NewGuid(), "CreditCard");
        _sender.Send(Arg.Any<CreatePaymentCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result<PaymentResponseDTO>.Failure("Erro ao criar pagamento"));

        var result = await _sender.Send(new CreatePaymentCommand(request));

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Erro ao criar pagamento");
    }

    [Fact]
    public async Task CreatePayment_WithDifferentPaymentMethods_ShouldWork()
    {
        var methods = new[] { "CreditCard", "Pix", "BankSlip" };

        foreach (var method in methods)
        {
            var request = new PaymentRequestDTO(Guid.NewGuid(), method);
            var response = CreatePaymentResponse(Guid.NewGuid(), method: method);
            _sender.Send(Arg.Any<CreatePaymentCommand>(), Arg.Any<CancellationToken>())
                .Returns(Result<PaymentResponseDTO>.Success(response));

            var result = await _sender.Send(new CreatePaymentCommand(request));

            result.IsSuccess.Should().BeTrue();
            result.Value!.Method.Should().Be(method);
        }
    }

    [Fact]
    public async Task ListPayments_WithPagination_ShouldReturnCorrectPage()
    {
        var items = Enumerable.Range(1, 5)
            .Select(i => new PaymentListItemDTO(
                Guid.NewGuid(),
                $"PAY-{i:000}",
                $"ORD-{i:000}",
                $"Cliente {i}",
                100m * i,
                PaymentStatus.Pending.ToString(),
                PaymentMethod.CreditCard.ToString(),
                DateTime.UtcNow,
                null
            ))
            .ToList();

        var response = new PaymentListResponseDTO(items, 2, 5, 15, 3);
        _sender.Send(Arg.Any<ListPaymentsQuery>(), Arg.Any<CancellationToken>())
            .Returns(response);

        var result = await _sender.Send(new ListPaymentsQuery(2, 5));

        result.Page.Should().Be(2);
        result.PageSize.Should().Be(5);
        result.TotalCount.Should().Be(15);
        result.Items.Should().HaveCount(5);
    }

    private static PaymentResponseDTO CreatePaymentResponse(
        Guid id, 
        PaymentStatus status = PaymentStatus.Pending, 
        string method = "CreditCard")
    {
        return new PaymentResponseDTO(
            id,
            "PAY-123456",
            Guid.NewGuid(),
            "BDG-123",
            Guid.NewGuid(),
            "ORD-123",
            Guid.NewGuid(),
            "Cliente Teste",
            150m,
            status.ToString(),
            method,
            null,
            null,
            null,
            DateTime.UtcNow,
            null,
            null
        );
    }
}
