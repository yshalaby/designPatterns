namespace DesignPatterns.Behavioral;

/// <summary>
/// STATE PATTERN
/// Allows an object to alter its behavior when its internal state changes.
/// The object will appear to change its class.
/// Use case: order lifecycle, traffic lights, vending machines, media player.
/// </summary>

// Context
public class Order
{
    public string OrderId { get; }
    private IOrderState _state;

    public Order(string orderId)
    {
        OrderId = orderId;
        _state  = new PendingState();
        Console.WriteLine($"  Order {OrderId} created — State: Pending");
    }

    public void TransitionTo(IOrderState state)
    {
        _state = state;
        Console.WriteLine($"  Order {OrderId} → State: {state.StateName}");
    }

    public void Confirm()  => _state.Confirm(this);
    public void Ship()     => _state.Ship(this);
    public void Deliver()  => _state.Deliver(this);
    public void Cancel()   => _state.Cancel(this);
}

// State interface
public interface IOrderState
{
    string StateName { get; }
    void Confirm(Order order);
    void Ship(Order order);
    void Deliver(Order order);
    void Cancel(Order order);
}

// Base state with default "invalid transition" handling
public abstract class BaseOrderState : IOrderState
{
    public abstract string StateName { get; }

    protected void Invalid(string action) =>
        Console.WriteLine($"  [State:{StateName}] Cannot '{action}' in current state.");

    public virtual void Confirm(Order o)  => Invalid("confirm");
    public virtual void Ship(Order o)     => Invalid("ship");
    public virtual void Deliver(Order o)  => Invalid("deliver");
    public virtual void Cancel(Order o)   => Invalid("cancel");
}

// Concrete states
public class PendingState : BaseOrderState
{
    public override string StateName => "Pending";

    public override void Confirm(Order order)
    {
        Console.WriteLine("  [Pending] Payment confirmed — ready to fulfill.");
        order.TransitionTo(new ConfirmedState());
    }

    public override void Cancel(Order order)
    {
        Console.WriteLine("  [Pending] Order cancelled before payment.");
        order.TransitionTo(new CancelledState());
    }
}

public class ConfirmedState : BaseOrderState
{
    public override string StateName => "Confirmed";

    public override void Ship(Order order)
    {
        Console.WriteLine("  [Confirmed] Items packed and handed to courier.");
        order.TransitionTo(new ShippedState());
    }

    public override void Cancel(Order order)
    {
        Console.WriteLine("  [Confirmed] Order cancelled — refund initiated.");
        order.TransitionTo(new CancelledState());
    }
}

public class ShippedState : BaseOrderState
{
    public override string StateName => "Shipped";

    public override void Deliver(Order order)
    {
        Console.WriteLine("  [Shipped] Package delivered to customer.");
        order.TransitionTo(new DeliveredState());
    }
}

public class DeliveredState : BaseOrderState
{
    public override string StateName => "Delivered";
    // Terminal state — no transitions allowed (all default to "Invalid")
}

public class CancelledState : BaseOrderState
{
    public override string StateName => "Cancelled";
    // Terminal state
}

public static class StateDemo
{
    public static void Run()
    {
        Console.WriteLine("\n=== STATE PATTERN ===");
        Console.WriteLine("Goal: Object behavior changes based on internal state.\n");

        Console.WriteLine("  -- Happy path --");
        var order1 = new Order("ORD-001");
        order1.Confirm();
        order1.Ship();
        order1.Deliver();
        order1.Cancel(); // invalid — already delivered

        Console.WriteLine("\n  -- Cancelled path --");
        var order2 = new Order("ORD-002");
        order2.Ship();   // invalid — not confirmed yet
        order2.Confirm();
        order2.Cancel();
    }
}
