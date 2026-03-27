namespace DesignPatterns.Structural;

/// <summary>
/// ADAPTER PATTERN
/// Converts the interface of a class into another interface that clients expect.
/// Use case: integrating legacy code, third-party APIs with incompatible interfaces.
/// </summary>

// What our app expects
public interface IPaymentProcessor
{
    bool ProcessPayment(string cardNumber, decimal amount, string currency);
}

// Legacy/third-party payment gateway with a different interface
public class LegacyPaymentGateway
{
    public string ChargeCard(int cardNum, double amountInCents, string currencyCode)
    {
        Console.WriteLine($"  [Legacy Gateway] Charged card ...{cardNum % 10000:D4} " +
                          $"${amountInCents / 100.0:F2} {currencyCode}");
        return "APPROVED";
    }
}

// Adapter bridges the gap
public class LegacyPaymentAdapter : IPaymentProcessor
{
    private readonly LegacyPaymentGateway _gateway = new();

    public bool ProcessPayment(string cardNumber, decimal amount, string currency)
    {
        // Adapt: string card → int, decimal dollars → double cents
        if (!int.TryParse(cardNumber.Replace("-", ""), out int cardNum))
            return false;

        var result = _gateway.ChargeCard(cardNum, (double)(amount * 100), currency);
        return result == "APPROVED";
    }
}

// New Stripe-style gateway (already compatible)
public class StripePaymentProcessor : IPaymentProcessor
{
    public bool ProcessPayment(string cardNumber, decimal amount, string currency)
    {
        Console.WriteLine($"  [Stripe] Charged card {cardNumber[^4..].PadLeft(cardNumber.Length, '*')} " +
                          $"${amount:F2} {currency}");
        return true;
    }
}

public static class AdapterDemo
{
    public static void Run()
    {
        Console.WriteLine("\n=== ADAPTER PATTERN ===");
        Console.WriteLine("Goal: Make incompatible interfaces work together.\n");

        // Both processors are used identically by the client
        IPaymentProcessor[] processors =
        {
            new LegacyPaymentAdapter(),  // wraps old gateway
            new StripePaymentProcessor() // native implementation
        };

        foreach (var processor in processors)
        {
            bool ok = processor.ProcessPayment("4111-1111-1111-1111", 99.99m, "USD");
            Console.WriteLine($"  Result: {(ok ? "Success" : "Failed")}");
        }
    }
}
