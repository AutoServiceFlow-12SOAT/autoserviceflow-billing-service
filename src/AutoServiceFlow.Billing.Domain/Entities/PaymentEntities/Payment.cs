using AutoServiceFlow.Billing.Domain.Enums;
using AutoServiceFlow.Billing.Domain.ValueObjects.Common;
using AutoServiceFlow.Billing.Domain.ValueObjects.Payments;

namespace AutoServiceFlow.Billing.Domain.Entities.PaymentEntities;

public sealed class Payment
{
    public Guid Id { get; private set; }
    public PaymentCode Code { get; private set; }
    public Guid BudgetId { get; private set; }
    public string BudgetCode { get; private set; }
    public Guid OrderId { get; private set; }
    public string OrderCode { get; private set; }
    public Guid ClientId { get; private set; }
    public string ClientName { get; private set; }
    public Money Amount { get; private set; }
    public PaymentStatus Status { get; private set; }
    public PaymentMethod Method { get; private set; }
    public ExternalPaymentId? ExternalId { get; private set; }
    public string? ExternalUrl { get; private set; }
    public string? FailureReason { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ProcessedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    private Payment() 
    { 
        Code = null!;
        BudgetCode = string.Empty;
        OrderCode = string.Empty;
        ClientName = string.Empty;
        Amount = Money.Zero;
    }

    private Payment(
        Guid budgetId,
        string budgetCode,
        Guid orderId,
        string orderCode,
        Guid clientId,
        string clientName,
        Money amount,
        PaymentMethod method,
        DateTime createdAt)
    {
        Id = Guid.NewGuid();
        Code = PaymentCode.Generate();
        BudgetId = budgetId;
        BudgetCode = budgetCode;
        OrderId = orderId;
        OrderCode = orderCode;
        ClientId = clientId;
        ClientName = clientName;
        Amount = amount;
        Status = PaymentStatus.Pending;
        Method = method;
        CreatedAt = createdAt;
    }

    public static Payment Create(
        Guid budgetId,
        string budgetCode,
        Guid orderId,
        string orderCode,
        Guid clientId,
        string clientName,
        decimal amount,
        PaymentMethod method,
        DateTime createdAt)
    {
        if (budgetId == Guid.Empty)
            throw new ArgumentException("ID do orçamento não pode ser vazio.", nameof(budgetId));

        if (orderId == Guid.Empty)
            throw new ArgumentException("ID da ordem não pode ser vazio.", nameof(orderId));

        if (amount <= 0)
            throw new ArgumentException("Valor do pagamento deve ser maior que zero.", nameof(amount));

        return new Payment(budgetId, budgetCode, orderId, orderCode, clientId, clientName, Money.FromPositive(amount), method, createdAt);
    }

    public void SetExternalPaymentInfo(string externalId, string? externalUrl)
    {
        ExternalId = ExternalPaymentId.Create(externalId);
        ExternalUrl = externalUrl;
        Status = PaymentStatus.Processing;
        ProcessedAt = DateTime.UtcNow;
    }

    public void MarkAsApproved(DateTime completedAt)
    {
        if (Status != PaymentStatus.Processing && Status != PaymentStatus.Pending)
            throw new InvalidOperationException("Somente pagamentos pendentes ou em processamento podem ser aprovados.");

        Status = PaymentStatus.Approved;
        CompletedAt = completedAt;
    }

    public void MarkAsRejected(string reason)
    {
        if (Status != PaymentStatus.Processing && Status != PaymentStatus.Pending)
            throw new InvalidOperationException("Somente pagamentos pendentes ou em processamento podem ser rejeitados.");

        Status = PaymentStatus.Rejected;
        FailureReason = reason;
        CompletedAt = DateTime.UtcNow;
    }

    public void Refund()
    {
        if (Status != PaymentStatus.Approved)
            throw new InvalidOperationException("Somente pagamentos aprovados podem ser reembolsados.");

        Status = PaymentStatus.Refunded;
    }

    public void Cancel()
    {
        if (Status == PaymentStatus.Approved || Status == PaymentStatus.Refunded)
            throw new InvalidOperationException("Pagamentos aprovados ou reembolsados não podem ser cancelados.");

        Status = PaymentStatus.Cancelled;
    }
}

