namespace DesignPatterns.Behavioral;

/// <summary>
/// OBSERVER PATTERN
/// Defines a one-to-many dependency: when one object changes state,
/// all dependents are notified automatically.
/// Use case: event systems, UI data binding, stock price alerts, pub/sub.
/// </summary>

// Observer interface
public interface IStockObserver
{
    void OnPriceChanged(string symbol, decimal oldPrice, decimal newPrice);
}

// Subject (Observable)
public class StockMarket
{
    private readonly Dictionary<string, decimal> _prices = new();
    private readonly List<IStockObserver> _observers = new();

    public void Subscribe(IStockObserver observer)     => _observers.Add(observer);
    public void Unsubscribe(IStockObserver observer)   => _observers.Remove(observer);

    public void UpdatePrice(string symbol, decimal newPrice)
    {
        _prices.TryGetValue(symbol, out var oldPrice);
        _prices[symbol] = newPrice;

        if (oldPrice != newPrice)
            NotifyAll(symbol, oldPrice, newPrice);
    }

    private void NotifyAll(string symbol, decimal oldPrice, decimal newPrice)
    {
        foreach (var observer in _observers)
            observer.OnPriceChanged(symbol, oldPrice, newPrice);
    }
}

// Concrete Observers
public class AlertObserver : IStockObserver
{
    private readonly string _name;
    private readonly decimal _threshold;

    public AlertObserver(string name, decimal threshold)
    {
        _name = name;
        _threshold = threshold;
    }

    public void OnPriceChanged(string symbol, decimal oldPrice, decimal newPrice)
    {
        var change = newPrice - oldPrice;
        if (Math.Abs(change) >= _threshold)
            Console.WriteLine($"  [Alert:{_name}] {symbol} moved ${change:+0.00;-0.00} → ${newPrice:F2} (threshold: ${_threshold})");
    }
}

public class AuditLogObserver : IStockObserver
{
    private readonly List<string> _log = new();

    public void OnPriceChanged(string symbol, decimal oldPrice, decimal newPrice)
    {
        var entry = $"{DateTime.Now:HH:mm:ss} | {symbol} | ${oldPrice:F2} → ${newPrice:F2}";
        _log.Add(entry);
        Console.WriteLine($"  [AuditLog] {entry}");
    }

    public IReadOnlyList<string> GetLog() => _log;
}

public static class ObserverDemo
{
    public static void Run()
    {
        Console.WriteLine("\n=== OBSERVER PATTERN ===");
        Console.WriteLine("Goal: Automatically notify multiple dependents when state changes.\n");

        var market  = new StockMarket();
        var alerter = new AlertObserver("BigMove", threshold: 5m);
        var audit   = new AuditLogObserver();

        market.Subscribe(alerter);
        market.Subscribe(audit);

        market.UpdatePrice("AAPL", 182.50m);
        market.UpdatePrice("AAPL", 185.00m); // +2.50 — no alert
        market.UpdatePrice("AAPL", 179.00m); // -6.00 — triggers alert
        market.UpdatePrice("MSFT", 380.00m);
        market.UpdatePrice("MSFT", 374.00m); // -6.00 — triggers alert

        Console.WriteLine($"\n  Total audit entries: {audit.GetLog().Count}");
    }
}
