using System.Globalization;

namespace Domain.ValueObjects;

public class Money
{
    private static readonly Dictionary<string, float> ExchangeRates = new()
    {
        ["USD"] = 1f,
        ["EUR"] = 0.9145f,
        ["JPY"] = 0.0057f,
        ["GBP"] = 1.1984f,
        ["CAD"] = 0.6421f,
        ["CHF"] = 1.0938f,
    };

    public Money(float amount, string currency = "EUR")
    {
        if (!ExchangeRates.TryGetValue(currency, out float rate))
        {
            throw new InvalidOperationException("Unsupported currency.");
        }
        InitialAmount = amount / rate;
        AmountInCurrency = amount;
        Currency = currency;
    }

    private float InitialAmount { get; }
    private float AmountInCurrency { get; }
    private string Currency { get; }

    public override string ToString()
    {
        return $"{AmountInCurrency.ToString(CultureInfo.InvariantCulture)} {Currency}";
    }

    public override bool Equals(object? obj)
    {
        return obj is Money other && MathF.Abs(InitialAmount - other.InitialAmount) <= 0.0001f;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(InitialAmount, Currency);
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
        if (!ExchangeRates.TryGetValue(newCurrency, out float value))
        {
            throw new InvalidOperationException("Unsupported currency.");
        }
        return new Money(InitialAmount * value, newCurrency);
    }
}