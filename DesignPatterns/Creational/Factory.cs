namespace DesignPatterns.Creational;

/// <summary>
/// FACTORY METHOD PATTERN
/// Defines an interface for creating objects but lets subclasses decide which class to instantiate.
/// Use case: notification system, payment processing, document export.
/// </summary>

// Product interface
public interface INotification
{
    void Send(string message);
}

// Concrete Products
public class EmailNotification : INotification
{
    private readonly string _email;
    public EmailNotification(string email) => _email = email;
    public void Send(string message) =>
        Console.WriteLine($"  [Factory] EMAIL to {_email}: {message}");
}

public class SmsNotification : INotification
{
    private readonly string _phone;
    public SmsNotification(string phone) => _phone = phone;
    public void Send(string message) =>
        Console.WriteLine($"  [Factory] SMS to {_phone}: {message}");
}

public class PushNotification : INotification
{
    private readonly string _deviceId;
    public PushNotification(string deviceId) => _deviceId = deviceId;
    public void Send(string message) =>
        Console.WriteLine($"  [Factory] PUSH to device {_deviceId}: {message}");
}

// Creator — the Factory
public static class NotificationFactory
{
    public static INotification Create(string type, string destination) =>
        type.ToLower() switch
        {
            "email" => new EmailNotification(destination),
            "sms"   => new SmsNotification(destination),
            "push"  => new PushNotification(destination),
            _       => throw new ArgumentException($"Unknown notification type: {type}")
        };
}

public static class FactoryDemo
{
    public static void Run()
    {
        Console.WriteLine("\n=== FACTORY METHOD PATTERN ===");
        Console.WriteLine("Goal: Create objects without specifying the exact class.\n");

        var notifications = new[]
        {
            NotificationFactory.Create("email", "user@example.com"),
            NotificationFactory.Create("sms",   "+1-555-0100"),
            NotificationFactory.Create("push",  "device-abc-123"),
        };

        foreach (var n in notifications)
            n.Send("Your order has shipped!");
    }
}
