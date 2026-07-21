namespace MetricsLab.Orders;

public class FulfillmentService
{
    public bool CanShip(string country, decimal weightKg)
    {
        if (string.IsNullOrWhiteSpace(country))
        {
            return false;
        }

        if (weightKg <= 0 || weightKg > 30)
        {
            return false;
        }

        var restricted = new[] { "XX", "YY" };
        if (restricted.Contains(country.ToUpperInvariant()))
        {
            return false;
        }

        return true;
    }

    public decimal EstimateShipping(decimal weightKg, string country)
    {
        if (!CanShip(country, weightKg))
        {
            throw new InvalidOperationException("Shipping unavailable");
        }

        var baseRate = 5.00m;
        var perKg = country == "US" ? 1.20m : 2.50m;
        return Math.Round(baseRate + (weightKg * perKg), 2);
    }
}
