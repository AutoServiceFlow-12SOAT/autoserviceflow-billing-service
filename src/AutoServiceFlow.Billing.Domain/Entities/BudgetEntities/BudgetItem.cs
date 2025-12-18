using AutoServiceFlow.Billing.Domain.ValueObjects.Common;

namespace AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;

public sealed class BudgetItem
{
    public Guid Id { get; private set; }
    public string Type { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public int Quantity { get; private set; }
    public Money UnitPrice { get; private set; }
    public Money TotalPrice { get; private set; }

    private BudgetItem() 
    { 
        Type = string.Empty;
        Name = string.Empty;
        Description = string.Empty;
        UnitPrice = Money.Zero;
        TotalPrice = Money.Zero;
    }

    private BudgetItem(string type, string name, string description, int quantity, Money unitPrice)
    {
        Id = Guid.NewGuid();
        Type = type;
        Name = name;
        Description = description;
        Quantity = quantity;
        UnitPrice = unitPrice;
        TotalPrice = unitPrice.Multiply(quantity);
    }

    public static BudgetItem CreateService(string name, string description, Money price)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Nome do serviço não pode ser vazio.", nameof(name));

        return new BudgetItem("Service", name, description ?? string.Empty, 1, price);
    }

    public static BudgetItem CreatePart(string name, string description, int quantity, Money unitPrice)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Nome da peça não pode ser vazio.", nameof(name));

        if (quantity <= 0)
            throw new ArgumentException("Quantidade deve ser maior que zero.", nameof(quantity));

        return new BudgetItem("Part", name, description ?? string.Empty, quantity, unitPrice);
    }
}

