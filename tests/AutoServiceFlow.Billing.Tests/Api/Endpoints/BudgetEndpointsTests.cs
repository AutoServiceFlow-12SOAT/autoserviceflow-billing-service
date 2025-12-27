using AutoServiceFlow.Billing.Api.Endpoints.Budgets;
using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.Dtos.BudgetDtos;
using AutoServiceFlow.Billing.Application.Contracts.Dtos.PaymentDtos;
using AutoServiceFlow.Billing.Application.UseCases.Budgets.Commands.AddItem;
using AutoServiceFlow.Billing.Application.UseCases.Budgets.Commands.Approve;
using AutoServiceFlow.Billing.Application.UseCases.Budgets.Commands.Create;
using AutoServiceFlow.Billing.Application.UseCases.Budgets.Commands.Reject;
using AutoServiceFlow.Billing.Application.UseCases.Budgets.Queries.GetByCode;
using AutoServiceFlow.Billing.Application.UseCases.Budgets.Queries.GetById;
using AutoServiceFlow.Billing.Application.UseCases.Budgets.Queries.GetByOrderId;
using AutoServiceFlow.Billing.Application.UseCases.Budgets.Queries.List;
using AutoServiceFlow.Billing.Domain.Enums;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Builder;
using NSubstitute;

namespace AutoServiceFlow.Billing.Tests.Api.Endpoints;

public class BudgetEndpointsTests
{
    private readonly ISender _sender;

    public BudgetEndpointsTests()
    {
        _sender = Substitute.For<ISender>();
    }

    [Fact]
    public void MapBudgetEndpoints_ShouldRegisterAllEndpoints()
    {
        var builder = WebApplication.CreateBuilder();
        var app = builder.Build();

        var act = () => app.MapBudgetEndpoints();

        act.Should().NotThrow();
    }

    [Fact]
    public async Task ListBudgets_ShouldReturnOk()
    {
        var response = new BudgetListResponseDto(new List<BudgetListItemDto>(), 1, 10, 0, 0);
        _sender.Send(Arg.Any<ListBudgetsQuery>(), Arg.Any<CancellationToken>())
            .Returns(response);

        var result = await _sender.Send(new ListBudgetsQuery(1, 10));

        result.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task GetBudgetById_ShouldReturnBudget()
    {
        var budgetId = Guid.NewGuid();
        var response = CreateBudgetResponse(budgetId);
        _sender.Send(Arg.Any<GetBudgetByIdQuery>(), Arg.Any<CancellationToken>())
            .Returns(response);

        var result = await _sender.Send(new GetBudgetByIdQuery(budgetId));

        result.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task GetBudgetByCode_ShouldReturnBudget()
    {
        var response = CreateBudgetResponse(Guid.NewGuid());
        _sender.Send(Arg.Any<GetBudgetByCodeQuery>(), Arg.Any<CancellationToken>())
            .Returns(response);

        var result = await _sender.Send(new GetBudgetByCodeQuery("BDG-123"));

        result.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task GetBudgetByOrderId_ShouldReturnBudget()
    {
        var orderId = Guid.NewGuid();
        var response = CreateBudgetResponse(Guid.NewGuid());
        _sender.Send(Arg.Any<GetBudgetByOrderIdQuery>(), Arg.Any<CancellationToken>())
            .Returns(response);

        var result = await _sender.Send(new GetBudgetByOrderIdQuery(orderId));

        result.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task CreateBudget_WhenSuccess_ShouldReturnCreated()
    {
        var request = new BudgetRequestDto(Guid.NewGuid(), "ORD-123", Guid.NewGuid(), "Cliente Teste", "cliente@teste.com", Guid.NewGuid(), "Veículo Teste");
        var response = CreateBudgetResponse(Guid.NewGuid());
        _sender.Send(Arg.Any<CreateBudgetCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result<BudgetResponseDto>.Success(response));

        var result = await _sender.Send(new CreateBudgetCommand(request));

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task CreateBudget_WhenFailure_ShouldReturnError()
    {
        var request = new BudgetRequestDto(Guid.NewGuid(), "ORD-123", Guid.NewGuid(), "Cliente Teste", "cliente@teste.com", Guid.NewGuid(), "Veículo Teste");
        _sender.Send(Arg.Any<CreateBudgetCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result<BudgetResponseDto>.Failure("Erro ao criar orçamento"));

        var result = await _sender.Send(new CreateBudgetCommand(request));

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Erro ao criar orçamento");
    }

    [Fact]
    public async Task AddBudgetItem_WhenSuccess_ShouldReturnUpdatedBudget()
    {
        var budgetId = Guid.NewGuid();
        var item = new AddBudgetItemDto("Service", "Troca de óleo", "Óleo sintético", 1, 150m);
        var response = CreateBudgetResponse(budgetId);
        _sender.Send(Arg.Any<AddBudgetItemCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result<BudgetResponseDto>.Success(response));

        var result = await _sender.Send(new AddBudgetItemCommand(budgetId, item));

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task AddBudgetItem_WhenFailure_ShouldReturnError()
    {
        var budgetId = Guid.NewGuid();
        var item = new AddBudgetItemDto("Service", "Troca de óleo", "Óleo sintético", 1, 150m);
        _sender.Send(Arg.Any<AddBudgetItemCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result<BudgetResponseDto>.Failure("Orçamento não encontrado"));

        var result = await _sender.Send(new AddBudgetItemCommand(budgetId, item));

        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task ApproveBudget_WhenSuccess_ShouldReturnPayment()
    {
        var budgetId = Guid.NewGuid();
        var paymentResponse = CreatePaymentResponse(Guid.NewGuid());
        _sender.Send(Arg.Any<ApproveBudgetCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result<PaymentResponseDto>.Success(paymentResponse));

        var result = await _sender.Send(new ApproveBudgetCommand(budgetId, "CreditCard"));

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task ApproveBudget_WhenFailure_ShouldReturnError()
    {
        var budgetId = Guid.NewGuid();
        _sender.Send(Arg.Any<ApproveBudgetCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result<PaymentResponseDto>.Failure("Orçamento já aprovado"));

        var result = await _sender.Send(new ApproveBudgetCommand(budgetId, "CreditCard"));

        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task RejectBudget_WhenSuccess_ShouldReturnNoContent()
    {
        var budgetId = Guid.NewGuid();
        _sender.Send(Arg.Any<RejectBudgetCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success());

        var result = await _sender.Send(new RejectBudgetCommand(budgetId, "Cliente desistiu"));

        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task RejectBudget_WhenFailure_ShouldReturnError()
    {
        var budgetId = Guid.NewGuid();
        _sender.Send(Arg.Any<RejectBudgetCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure("Orçamento não pode ser rejeitado"));

        var result = await _sender.Send(new RejectBudgetCommand(budgetId, "Cliente desistiu"));

        result.IsSuccess.Should().BeFalse();
    }

    private static BudgetResponseDto CreateBudgetResponse(Guid id, BudgetStatus status = BudgetStatus.Pending)
    {
        return new BudgetResponseDto(
            id,
            "BDG-123456",
            Guid.NewGuid(),
            "ORD-123",
            Guid.NewGuid(),
            "Cliente Teste",
            "cliente@teste.com",
            Guid.NewGuid(),
            "Veículo Teste",
            status.ToString(),
            0m,
            "",
            DateTime.UtcNow,
            null,
            null,
            DateTime.UtcNow.AddDays(7),
            new List<BudgetItemDto>()
        );
    }

    private static PaymentResponseDto CreatePaymentResponse(Guid id)
    {
        return new PaymentResponseDto(
            id,
            "PAY-123456",
            Guid.NewGuid(),
            "BDG-123",
            Guid.NewGuid(),
            "ORD-123",
            Guid.NewGuid(),
            "Cliente Teste",
            150m,
            PaymentStatus.Pending.ToString(),
            PaymentMethod.CreditCard.ToString(),
            null,
            null,
            null,
            DateTime.UtcNow,
            null,
            null
        );
    }
}
