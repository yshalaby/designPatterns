namespace DesignPatterns.Structural;

/// <summary>
/// FACADE PATTERN
/// Provides a simplified interface to a complex subsystem.
/// Use case: home theater system, compiler, e-commerce checkout, video conversion.
/// </summary>

// Complex subsystems
public class InventoryService
{
    public bool Reserve(string productId, int qty)
    {
        Console.WriteLine($"  [Inventory] Reserved {qty}x {productId}");
        return true;
    }
}

public class PaymentService
{
    public bool Charge(string cardToken, decimal amount)
    {
        Console.WriteLine($"  [Payment] Charged ${amount:F2} to card token {cardToken}");
        return true;
    }
}

public class TaxService
{
    public decimal Calculate(decimal subtotal, string region)
    {
        var rate = region == "CA" ? 0.095m : 0.07m;
        var tax = Math.Round(subtotal * rate, 2);
        Console.WriteLine($"  [Tax] {region} tax ({rate:P1}): ${tax}");
        return tax;
    }
}

public class ShippingService
{
    public string CreateLabel(string orderId, string address)
    {
        var tracking = $"TRK-{orderId.GetHashCode():X8}";
        Console.WriteLine($"  [Shipping] Label created. Tracking: {tracking} → {address}");
        return tracking;
    }
}

public class EmailService
{
    public void SendConfirmation(string email, string orderId, string tracking)
    {
        Console.WriteLine($"  [Email] Confirmation sent to {email} | Order:{orderId} | Tracking:{tracking}");
    }
}

// FACADE — one simple method hides all the complexity
public class OrderFacade
{
    private readonly InventoryService _inventory = new();
    private readonly PaymentService   _payment   = new();
    private readonly TaxService       _tax       = new();
    private readonly ShippingService  _shipping  = new();
    private readonly EmailService     _email     = new();

    public bool PlaceOrder(string orderId, string productId, int qty,
                           decimal price, string cardToken,
                           string email, string address, string region)
    {
        Console.WriteLine($"\n  Processing order {orderId}...");

        if (!_inventory.Reserve(productId, qty)) return false;

        var subtotal = price * qty;
        var tax      = _tax.Calculate(subtotal, region);
        var total    = subtotal + tax;

        if (!_payment.Charge(cardToken, total)) return false;

        var tracking = _shipping.CreateLabel(orderId, address);
        _email.SendConfirmation(email, orderId, tracking);

        Console.WriteLine($"  Order {orderId} complete! Total: ${total:F2}");
        return true;
    }
}

public static class FacadeDemo
{
    public static void Run()
    {
        Console.WriteLine("\n=== FACADE PATTERN ===");
        Console.WriteLine("Goal: One simple call hides a complex multi-step process.\n");

        var facade = new OrderFacade();
        facade.PlaceOrder(
            orderId:   "ORD-2024-001",
            productId: "LAPTOP-PRO-15",
            qty:       1,
            price:     1299.99m,
            cardToken: "tok_abc123",
            email:     "alice@example.com",
            address:   "123 Main St, San Francisco, CA",
            region:    "CA"
        );
    }
}
