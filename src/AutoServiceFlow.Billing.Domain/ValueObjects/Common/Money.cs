using AutoServiceFlow.Billing.Domain.Common;

namespace AutoServiceFlow.Billing.Domain.ValueObjects.Common;

public sealed class Money : ValueObject
{
    public decimal Amount { get; }

    private Money(decimal amount) => Amount = amount;

    public static Money From(decimal amount) => new(amount);

    public static Money FromPositive(decimal amount)
    {
        if (amount < 0)
            throw new ArgumentException("Valor não pode ser negativo.", nameof(amount));
        return new Money(amount);
    }

    public static Money Zero => new(0);

    public Money Add(Money other) => new(Amount + other.Amount);
    public Money Subtract(Money other) => new(Amount - other.Amount);
    public Money Multiply(int quantity) => new(Amount * quantity);

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Amount;
    }

    public static implicit operator decimal(Money money) => money.Amount;
    public override string ToString() => Amount.ToString("C");
}

