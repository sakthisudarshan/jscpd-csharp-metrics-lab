namespace MetricsLab.Billing;

public class SettlementProcessor
{
    public decimal CalculateFee(decimal amount, string currency)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount));
        }

        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new ArgumentException("Currency is required", nameof(currency));
        }

        currency = currency.ToUpperInvariant();
        var baseFee = amount * 0.029m;
        var fixedFee = currency == "USD" ? 0.30m : 0.25m;
        var regionalFee = currency == "EUR" ? 0.05m : 0m;

        return Math.Round(baseFee + fixedFee + regionalFee, 2);
    }

    public bool IsSupportedCurrency(string currency)
    {
        var supported = new[] { "USD", "EUR", "GBP", "INR" };
        return supported.Contains(currency.ToUpperInvariant());
    }
}
