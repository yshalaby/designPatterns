namespace DesignPatterns.Creational;

/// <summary>
/// ABSTRACT FACTORY PATTERN
/// Produces families of related objects without specifying their concrete classes.
/// Use case: cross-platform UI toolkit, themed component libraries.
/// </summary>

// Abstract products
public interface IButton  { string Render(); }
public interface ICheckbox { string Render(); }

// Concrete products — Windows family
public class WindowsButton  : IButton   { public string Render() => "[Windows Button]  ▓▓ OK ▓▓"; }
public class WindowsCheckbox : ICheckbox { public string Render() => "[Windows Checkbox] [X]"; }

// Concrete products — macOS family
public class MacButton   : IButton   { public string Render() => "[macOS Button]  ( OK )"; }
public class MacCheckbox : ICheckbox { public string Render() => "[macOS Checkbox] ✅"; }

// Abstract Factory interface
public interface IUIFactory
{
    IButton   CreateButton();
    ICheckbox CreateCheckbox();
}

// Concrete Factories
public class WindowsUIFactory : IUIFactory
{
    public IButton   CreateButton()   => new WindowsButton();
    public ICheckbox CreateCheckbox() => new WindowsCheckbox();
}

public class MacUIFactory : IUIFactory
{
    public IButton   CreateButton()   => new MacButton();
    public ICheckbox CreateCheckbox() => new MacCheckbox();
}

// Client — uses the factory without knowing concrete types
public class ApplicationUI
{
    private readonly IButton _button;
    private readonly ICheckbox _checkbox;

    public ApplicationUI(IUIFactory factory)
    {
        _button   = factory.CreateButton();
        _checkbox = factory.CreateCheckbox();
    }

    public void RenderUI()
    {
        Console.WriteLine($"  {_button.Render()}");
        Console.WriteLine($"  {_checkbox.Render()}");
    }
}

public static class AbstractFactoryDemo
{
    public static void Run()
    {
        Console.WriteLine("\n=== ABSTRACT FACTORY PATTERN ===");
        Console.WriteLine("Goal: Create families of related objects that work together.\n");

        Console.WriteLine("  -- Windows UI --");
        new ApplicationUI(new WindowsUIFactory()).RenderUI();

        Console.WriteLine("  -- macOS UI --");
        new ApplicationUI(new MacUIFactory()).RenderUI();
    }
}
