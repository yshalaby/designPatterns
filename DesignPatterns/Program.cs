using DesignPatterns.Creational;
using DesignPatterns.Structural;
using DesignPatterns.Behavioral;

Console.WriteLine("╔══════════════════════════════════════════════════╗");
Console.WriteLine("║        .NET Design Patterns Showcase             ║");
Console.WriteLine("╠══════════════════════════════════════════════════╣");
Console.WriteLine("║  Creational  │  Structural  │  Behavioral        ║");
Console.WriteLine("║  Singleton   │  Adapter     │  Observer          ║");
Console.WriteLine("║  Factory     │  Decorator   │  Strategy          ║");
Console.WriteLine("║  Abs.Factory │  Facade      │  Command           ║");
Console.WriteLine("║  Builder     │  Proxy       │  Chain of Resp.    ║");
Console.WriteLine("║  Prototype   │  Composite   │  State             ║");
Console.WriteLine("║              │              │  Mediator          ║");
Console.WriteLine("║              │              │  Template Method   ║");
Console.WriteLine("╚══════════════════════════════════════════════════╝");

// ── CREATIONAL PATTERNS ───────────────────────────────────────────────────────
Console.WriteLine("\n\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
Console.WriteLine("         CREATIONAL PATTERNS");
Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");

SingletonDemo.Run();
FactoryDemo.Run();
AbstractFactoryDemo.Run();
BuilderDemo.Run();
PrototypeDemo.Run();

// ── STRUCTURAL PATTERNS ───────────────────────────────────────────────────────
Console.WriteLine("\n\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
Console.WriteLine("         STRUCTURAL PATTERNS");
Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");

AdapterDemo.Run();
DecoratorDemo.Run();
FacadeDemo.Run();
ProxyDemo.Run();
CompositeDemo.Run();

// ── BEHAVIORAL PATTERNS ───────────────────────────────────────────────────────
Console.WriteLine("\n\n━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
Console.WriteLine("         BEHAVIORAL PATTERNS");
Console.WriteLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");

ObserverDemo.Run();
StrategyDemo.Run();
CommandDemo.Run();
ChainOfResponsibilityDemo.Run();
StateDemo.Run();
MediatorDemo.Run();
TemplateMethodDemo.Run();

Console.WriteLine("\n\nAll design patterns demonstrated successfully.");
