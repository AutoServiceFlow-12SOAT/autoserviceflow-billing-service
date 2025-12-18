using System.Text.RegularExpressions;
using AutoServiceFlow.Billing.Domain.Common;

namespace AutoServiceFlow.Billing.Domain.ValueObjects.Payments;

public sealed partial class PaymentCode : ValueObject
{
    public string Value { get; }

    private PaymentCode(string value) => Value = value;

    public static PaymentCode Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Código do pagamento não pode ser vazio.", nameof(value));

        if (!PaymentCodeRegex().IsMatch(value))
            throw new ArgumentException("Formato do código do pagamento inválido. Use: PAY-XXXXXXXX", nameof(value));

        return new PaymentCode(value.ToUpperInvariant());
    }

    public static PaymentCode Generate()
    {
        var timestamp = DateTime.UtcNow.ToString("yyyyMMdd");
        var random = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        return new PaymentCode($"PAY-{timestamp}{random}");
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public static implicit operator string(PaymentCode code) => code.Value;
    public override string ToString() => Value;

    [GeneratedRegex(@"^PAY-[A-Z0-9]{14}$")]
    private static partial Regex PaymentCodeRegex();
}

