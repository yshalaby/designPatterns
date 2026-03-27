namespace DesignPatterns.Structural;

/// <summary>
/// DECORATOR PATTERN
/// Attaches additional responsibilities to an object dynamically.
/// Wraps an object to add behavior without modifying its class.
/// Use case: middleware pipelines, logging wrappers, caching layers, input validation.
/// </summary>

// Core component interface
public interface ICoffee
{
    string Description { get; }
    decimal Cost { get; }
}

// Concrete component
public class SimpleCoffee : ICoffee
{
    public string Description => "Coffee";
    public decimal Cost => 1.00m;
}

// Base decorator — implements the same interface and holds a reference
public abstract class CoffeeDecorator : ICoffee
{
    protected readonly ICoffee _coffee;
    protected CoffeeDecorator(ICoffee coffee) => _coffee = coffee;

    public virtual string  Description => _coffee.Description;
    public virtual decimal Cost        => _coffee.Cost;
}

// Concrete decorators
public class MilkDecorator : CoffeeDecorator
{
    public MilkDecorator(ICoffee coffee) : base(coffee) { }
    public override string  Description => _coffee.Description + ", Milk";
    public override decimal Cost        => _coffee.Cost + 0.25m;
}

public class SugarDecorator : CoffeeDecorator
{
    public SugarDecorator(ICoffee coffee) : base(coffee) { }
    public override string  Description => _coffee.Description + ", Sugar";
    public override decimal Cost        => _coffee.Cost + 0.10m;
}

public class VanillaDecorator : CoffeeDecorator
{
    public VanillaDecorator(ICoffee coffee) : base(coffee) { }
    public override string  Description => _coffee.Description + ", Vanilla";
    public override decimal Cost        => _coffee.Cost + 0.50m;
}

public class WhipDecorator : CoffeeDecorator
{
    public WhipDecorator(ICoffee coffee) : base(coffee) { }
    public override string  Description => _coffee.Description + ", Whip";
    public override decimal Cost        => _coffee.Cost + 0.35m;
}

public static class DecoratorDemo
{
    public static void Run()
    {
        Console.WriteLine("\n=== DECORATOR PATTERN ===");
        Console.WriteLine("Goal: Add behavior to objects dynamically by wrapping them.\n");

        ICoffee coffee = new SimpleCoffee();
        Print(coffee);

        // Add milk
        coffee = new MilkDecorator(coffee);
        Print(coffee);

        // Add sugar and milk
        coffee = new SugarDecorator(coffee);
        Print(coffee);

        // Full fancy latte
        ICoffee fancyLatte = new WhipDecorator(
                             new VanillaDecorator(
                             new MilkDecorator(
                             new SugarDecorator(
                             new SimpleCoffee()))));
        Console.WriteLine("\n  Fancy Latte:");
        Print(fancyLatte);
    }

    private static void Print(ICoffee c) =>
        Console.WriteLine($"  {c.Description,-45} ${c.Cost:F2}");
}
