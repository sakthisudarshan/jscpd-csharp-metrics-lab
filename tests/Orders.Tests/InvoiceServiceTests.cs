namespace MetricsLab.Orders.Tests;

public class InvoiceServiceTests
{
    private InvoiceService _service = new();

    public void CanShip_AllowsValidUsOrder()
    {
        var canShip = _service.CanShip("US", 2.5m);
        AssertTrue(canShip, "Expected shippable order");
    }

    public void CanShip_RejectsRestrictedCountry()
    {
        var canShip = _service.CanShip("XX", 2.5m);
        AssertFalse(canShip, "Expected restricted country");
    }

    public void EstimateShipping_CalculatesUsRate()
    {
        var cost = _service.EstimateShipping(2m, "US");
        AssertEquals(7.40m, cost);
    }

    private static void AssertTrue(bool condition, string message)
    {
        if (!condition)
        {
            throw new Exception(message);
        }
    }

    private static void AssertFalse(bool condition, string message)
    {
        if (condition)
        {
            throw new Exception(message);
        }
    }

    private static void AssertEquals(decimal expected, decimal actual)
    {
        if (expected != actual)
        {
            throw new Exception($"Expected {expected} but got {actual}");
        }
    }
}
