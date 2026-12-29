using System.Globalization;

namespace Domain.ValueObjects;

public sealed class Money : IComparable<Money>, IEquatable<Money>
{
    private static readonly Dictionary<string, decimal> ExchangeRates = new()
    {
        ["USD"] = 1m,
        ["EUR"] = 0.9145m,
        ["JPY"] = 0.0057m,
        ["GBP"] = 1.1984m,
        ["CAD"] = 0.6421m,
        ["CHF"] = 1.0938m,
    };

    public Money(decimal amount, string currency = "EUR")
    {
        if (string.IsNullOrWhiteSpace(currency) || !ExchangeRates.TryGetValue(currency, out _))
        {
            throw new InvalidOperationException("Unsupported currency.");
        }

        AmountInCurrency = amount;
        Currency = currency;
    }

    private Money()
    {
        // Required by EF core
    }

    public decimal AmountInUsd => AmountInCurrency / ExchangeRates[Currency];
    public decimal AmountInCurrency { get; private set; }
    public string Currency { get; private set; } = string.Empty;

    public override string ToString()
    {
        return $"{Math.Round(AmountInCurrency, 2).ToString(CultureInfo.InvariantCulture)} {Currency}";
    }

    public bool Equals(Money? other)
    {
        return other is not null && AmountInCurrency == other.AmountInCurrency && Currency == other.Currency;
    }

    public override bool Equals(object? obj)
    {
        return obj is Money other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(AmountInCurrency, Currency);
    }
    
    public int CompareTo(Money? other)
    {
        if (other is null) return 1;
        if (other.Currency != Currency)
        {
            throw new InvalidOperationException("Cannot compare different currencies.");
        }

        return Math.Round(AmountInCurrency, 4).CompareTo(Math.Round(other.AmountInCurrency, 4));
    }

    public static bool operator <(Money left, Money right) => left.CompareTo(right) < 0;
    public static bool operator >(Money left, Money right) => left.CompareTo(right) > 0;
    public static bool operator <=(Money left, Money right) => left.CompareTo(right) <= 0;
    public static bool operator >=(Money left, Money right) => left.CompareTo(right) >= 0;
    public static bool operator ==(Money? left, Money? right) => Equals(left,right);
    public static bool operator !=(Money? left, Money? right) => !Equals(left,right);

    public Money Add(Money other)
    {
        return Currency != other.Currency
            ? throw new InvalidOperationException("Different currencies cannot be added.")
            : new Money(AmountInCurrency + other.AmountInCurrency, Currency);
    }

    public Money ChangeCurrency(string newCurrency)
    {
        return string.IsNullOrWhiteSpace(newCurrency) || !ExchangeRates.TryGetValue(newCurrency, out decimal value)
            ? throw new InvalidOperationException("Unsupported currency.")
            : new Money(AmountInUsd * value, newCurrency);
    }
}