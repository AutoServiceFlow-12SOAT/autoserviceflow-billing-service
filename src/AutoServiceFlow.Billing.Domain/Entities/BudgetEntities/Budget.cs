using AutoServiceFlow.Billing.Domain.Constants;
using AutoServiceFlow.Billing.Domain.Enums;
using AutoServiceFlow.Billing.Domain.ValueObjects.Budgets;
using AutoServiceFlow.Billing.Domain.ValueObjects.Common;

namespace AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;

public sealed class Budget
{
    public Guid Id { get; private set; }
    public BudgetCode Code { get; private set; }
    public Guid OrderId { get; private set; }
    public string OrderCode { get; private set; }
    public Guid ClientId { get; private set; }
    public string ClientName { get; private set; }
    public string ClientEmail { get; private set; }
    public Guid VehicleId { get; private set; }
    public string VehicleDescription { get; private set; }
    public BudgetStatus Status { get; private set; }
    public Money TotalAmount { get; private set; }
    public string Notes { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ApprovedAt { get; private set; }
    public DateTime? RejectedAt { get; private set; }
    public DateTime ExpiresAt { get; private set; }

    public List<BudgetItem> Items { get; private set; } = [];

    private Budget() 
    { 
        Code = null!;
        OrderCode = string.Empty;
        ClientName = string.Empty;
        ClientEmail = string.Empty;
        VehicleDescription = string.Empty;
        Notes = string.Empty;
        TotalAmount = Money.Zero;
    }

    private Budget(
        Guid orderId,
        string orderCode,
        Guid clientId,
        string clientName,
        string clientEmail,
        Guid vehicleId,
        string vehicleDescription,
        DateTime createdAt)
    {
        Id = Guid.NewGuid();
        Code = BudgetCode.Generate();
        OrderId = orderId;
        OrderCode = orderCode;
        ClientId = clientId;
        ClientName = clientName;
        ClientEmail = clientEmail;
        VehicleId = vehicleId;
        VehicleDescription = vehicleDescription;
        Status = BudgetStatus.Pending;
        TotalAmount = Money.Zero;
        Notes = string.Empty;
        CreatedAt = createdAt;
        ExpiresAt = createdAt.AddDays(BusinessRules.BudgetExpirationDays);
    }

    public static Budget Create(
        Guid orderId,
        string orderCode,
        Guid clientId,
        string clientName,
        string clientEmail,
        Guid vehicleId,
        string vehicleDescription,
        DateTime createdAt)
    {
        if (orderId == Guid.Empty)
            throw new ArgumentException("ID da ordem não pode ser vazio.", nameof(orderId));

        if (string.IsNullOrWhiteSpace(orderCode))
            throw new ArgumentException("Código da ordem não pode ser vazio.", nameof(orderCode));

        if (clientId == Guid.Empty)
            throw new ArgumentException("ID do cliente não pode ser vazio.", nameof(clientId));

        if (string.IsNullOrWhiteSpace(clientName))
            throw new ArgumentException("Nome do cliente não pode ser vazio.", nameof(clientName));

        return new Budget(orderId, orderCode, clientId, clientName, clientEmail, vehicleId, vehicleDescription, createdAt);
    }

    public void AddItem(BudgetItem item)
    {
        if (Status != BudgetStatus.Pending)
            throw new InvalidOperationException("Não é possível adicionar itens a um orçamento que não está pendente.");

        if (Items.Count >= BusinessRules.MaxItemsPerBudget)
            throw new InvalidOperationException(BusinessRules.ErrorMessages.MaxItemsExceeded);

        if (item.TotalPrice.Amount > BusinessRules.MaxSingleItemAmount)
            throw new InvalidOperationException(BusinessRules.ErrorMessages.ItemAmountExceeded);

        Items.Add(item);
        RecalculateTotal();

        if (TotalAmount.Amount > BusinessRules.MaxBudgetAmount)
        {
            Items.Remove(item);
            RecalculateTotal();
            throw new InvalidOperationException(BusinessRules.ErrorMessages.BudgetAmountExceeded);
        }
    }

    public void AddService(string name, string description, decimal price)
    {
        var item = BudgetItem.CreateService(name, description, Money.FromPositive(price));
        AddItem(item);
    }

    public void AddPart(string name, string description, int quantity, decimal unitPrice)
    {
        var item = BudgetItem.CreatePart(name, description, quantity, Money.FromPositive(unitPrice));
        AddItem(item);
    }

    public void Approve(DateTime approvedAt)
    {
        if (Status != BudgetStatus.Pending)
            throw new InvalidOperationException("Somente orçamentos pendentes podem ser aprovados.");

        if (approvedAt > ExpiresAt)
            throw new InvalidOperationException(BusinessRules.ErrorMessages.BudgetExpired);

        if (Items.Count == 0)
            throw new InvalidOperationException("Não é possível aprovar um orçamento sem itens.");

        if (TotalAmount.Amount < BusinessRules.MinBudgetAmount)
            throw new InvalidOperationException(BusinessRules.ErrorMessages.BudgetAmountTooLow);

        Status = BudgetStatus.Approved;
        ApprovedAt = approvedAt;
    }

    public void Reject(DateTime rejectedAt, string reason)
    {
        if (Status != BudgetStatus.Pending)
            throw new InvalidOperationException("Somente orçamentos pendentes podem ser rejeitados.");

        Status = BudgetStatus.Rejected;
        RejectedAt = rejectedAt;
        Notes = reason ?? string.Empty;
    }

    public void Cancel()
    {
        if (Status == BudgetStatus.Approved)
            throw new InvalidOperationException("Não é possível cancelar um orçamento já aprovado.");

        Status = BudgetStatus.Cancelled;
    }

    public void MarkAsExpired()
    {
        if (Status != BudgetStatus.Pending)
            return;

        Status = BudgetStatus.Expired;
    }

    public void UpdateNotes(string notes)
    {
        Notes = notes ?? string.Empty;
    }

    public bool IsExpired() => DateTime.UtcNow > ExpiresAt;

    private void RecalculateTotal()
    {
        TotalAmount = Items.Aggregate(Money.Zero, (sum, item) => sum.Add(item.TotalPrice));
    }
}
