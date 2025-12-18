using System.Text.RegularExpressions;
using AutoServiceFlow.Billing.Domain.Common;

namespace AutoServiceFlow.Billing.Domain.ValueObjects.Budgets;

public sealed partial class BudgetCode : ValueObject
{
    public string Value { get; }

    private BudgetCode(string value) => Value = value;

    public static BudgetCode Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Código do orçamento não pode ser vazio.", nameof(value));

        if (!BudgetCodeRegex().IsMatch(value))
            throw new ArgumentException("Formato do código do orçamento inválido. Use: ORC-XXXXXXXX", nameof(value));

        return new BudgetCode(value.ToUpperInvariant());
    }

    public static BudgetCode Generate()
    {
        var timestamp = DateTime.UtcNow.ToString("yyyyMMdd");
        var random = Guid.NewGuid().ToString("N")[..6].ToUpperInvariant();
        return new BudgetCode($"ORC-{timestamp}{random}");
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public static implicit operator string(BudgetCode code) => code.Value;
    public override string ToString() => Value;

    [GeneratedRegex(@"^ORC-[A-Z0-9]{14}$")]
    private static partial Regex BudgetCodeRegex();
}

