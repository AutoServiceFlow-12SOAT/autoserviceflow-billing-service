using AutoServiceFlow.Billing.Domain.Common;

namespace AutoServiceFlow.Billing.Domain.ValueObjects.Payments;

public sealed class ExternalPaymentId : ValueObject
{
    public string Value { get; }

    private ExternalPaymentId(string value) => Value = value;

    public static ExternalPaymentId Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("ID externo do pagamento não pode ser vazio.", nameof(value));

        if (value.Length > 100)
            throw new ArgumentException("ID externo do pagamento não pode ter mais de 100 caracteres.", nameof(value));

        return new ExternalPaymentId(value);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public static implicit operator string(ExternalPaymentId id) => id.Value;
    public override string ToString() => Value;
}

