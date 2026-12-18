using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;

namespace Domain.ValueObjects;

public class Money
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
    public string Currency { get; private set; } = null!;

    public override string ToString()
    {
        return $"{Math.Round(AmountInCurrency, 2).ToString(CultureInfo.InvariantCulture)} {Currency}";
    }

    public override bool Equals(object? obj)
    {
        return obj is Money other && Math.Round(AmountInUsd, 4) == Math.Round(other.AmountInUsd, 4);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Math.Round(AmountInUsd, 4));
    }

    public Money Add(Money other)
    {
        if (Currency != other.Currency)
        {
            throw new InvalidOperationException("Different currencies cannot be added.");
        }
        return new Money(AmountInCurrency + other.AmountInCurrency, Currency);
    }

    public Money ChangeCurrency(string newCurrency)
    {
        if (string.IsNullOrWhiteSpace(newCurrency) || !ExchangeRates.TryGetValue(newCurrency, out decimal value))
        {
            throw new InvalidOperationException("Unsupported currency.");
        }
        return new Money(AmountInUsd * value, newCurrency);
    }
}