using AutoServiceFlow.Billing.Application.Common;
using AutoServiceFlow.Billing.Application.Contracts.Dtos.PaymentDtos;
using AutoServiceFlow.Billing.Domain.Entities.PaymentEntities;
using AutoServiceFlow.Billing.Domain.Enums;
using AutoServiceFlow.Billing.Domain.Interfaces;
using AutoServiceFlow.Billing.Domain.Interfaces.BudgetInterfaces;
using AutoServiceFlow.Billing.Domain.Interfaces.PaymentInterfaces;
using MediatR;

namespace AutoServiceFlow.Billing.Application.UseCases.Payments.Commands.Create;

public sealed class CreatePaymentHandler : IRequestHandler<CreatePaymentCommand, Result<PaymentResponseDto>>
{
    private readonly IBudgetRepository _budgetRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePaymentHandler(
        IBudgetRepository budgetRepository,
        IPaymentRepository paymentRepository,
        IUnitOfWork unitOfWork)
    {
        _budgetRepository = budgetRepository;
        _paymentRepository = paymentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<PaymentResponseDto>> Handle(CreatePaymentCommand command, CancellationToken ct)
    {
        var request = command.Request;

        var budget = await _budgetRepository.GetByIdAsync(request.BudgetId, ct)
            ?? throw new KeyNotFoundException("Orçamento não encontrado.");

        if (budget.Status != BudgetStatus.Approved)
            throw new InvalidOperationException("Somente orçamentos aprovados podem gerar pagamentos.");

        var existingPayment = await _paymentRepository.GetByBudgetIdAsync(request.BudgetId, ct);
        if (existingPayment is not null)
            throw new InvalidOperationException("Já existe um pagamento para este orçamento.");

        var paymentMethod = Enum.Parse<PaymentMethod>(request.PaymentMethod, ignoreCase: true);

        var payment = Payment.Create(
            budget.Id,
            budget.Code.Value,
            budget.OrderId,
            budget.OrderCode,
            budget.ClientId,
            budget.ClientName,
            budget.TotalAmount.Amount,
            paymentMethod,
            DateTime.UtcNow);

        await _unitOfWork.ExecuteAsync(async _ =>
        {
            await _paymentRepository.AddAsync(payment, ct);
        }, ct);

        return Result.Success(MapToResponse(payment));
    }

    private static PaymentResponseDto MapToResponse(Payment payment) => new(
        payment.Id,
        payment.Code.Value,
        payment.BudgetId,
        payment.BudgetCode,
        payment.OrderId,
        payment.OrderCode,
        payment.ClientId,
        payment.ClientName,
        payment.Amount.Amount,
        payment.Status.ToString(),
        payment.Method.ToString(),
        payment.ExternalId?.Value,
        payment.ExternalUrl,
        payment.FailureReason,
        payment.CreatedAt,
        payment.ProcessedAt,
        payment.CompletedAt);
}

