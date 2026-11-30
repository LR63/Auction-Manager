namespace Domain.ValueObjects;

public class Money(float amount, string currency = "USD")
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

    public float InitialAmount { get; } = amount;
    public float AmountInCurrency { get; } = amount * ExchangeRates[currency];
    public string Currency { get; } = currency;
}