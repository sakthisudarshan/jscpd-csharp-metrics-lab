namespace MetricsLab.Billing.Tests;

public class PaymentProcessorTests
{
    private PaymentProcessor _processor = new();

    public void CalculateFee_ReturnsRoundedValue()
    {
        var fee = _processor.CalculateFee(100m, "USD");
        AssertEquals(3.20m, fee);
    }

    public void CalculateFee_ThrowsForZeroAmount()
    {
        try
        {
            _processor.CalculateFee(0m, "USD");
            throw new Exception("Expected exception");
        }
        catch (ArgumentOutOfRangeException)
        {
            // expected
        }
    }

    public void SupportedCurrency_AcceptsUsd()
    {
        var supported = _processor.IsSupportedCurrency("usd");
        AssertTrue(supported, "USD should be supported");
    }

    private static void AssertEquals(decimal expected, decimal actual)
    {
        if (expected != actual)
        {
            throw new Exception($"Expected {expected} but got {actual}");
        }
    }

    private static void AssertTrue(bool condition, string message)
    {
        if (!condition)
        {
            throw new Exception(message);
        }
    }
}
