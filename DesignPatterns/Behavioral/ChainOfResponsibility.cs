namespace DesignPatterns.Behavioral;

/// <summary>
/// CHAIN OF RESPONSIBILITY PATTERN
/// Passes a request along a chain of handlers; each decides to handle it or pass it on.
/// Use case: middleware pipelines, request validation, logging levels, approval workflows.
/// </summary>

public class SupportTicket
{
    public string Id       { get; init; } = "";
    public string Issue    { get; init; } = "";
    public int    Severity { get; init; } // 1=Low, 2=Medium, 3=High, 4=Critical
}

// Handler base
public abstract class SupportHandler
{
    protected SupportHandler? Next;

    public SupportHandler SetNext(SupportHandler next)
    {
        Next = next;
        return next; // allows chaining: a.SetNext(b).SetNext(c)
    }

    public abstract void Handle(SupportTicket ticket);
}

// Concrete handlers
public class Level1Support : SupportHandler
{
    public override void Handle(SupportTicket ticket)
    {
        if (ticket.Severity == 1)
            Console.WriteLine($"  [L1 Support] Resolved ticket {ticket.Id}: {ticket.Issue}");
        else
        {
            Console.WriteLine($"  [L1 Support] Severity {ticket.Severity} — escalating...");
            Next?.Handle(ticket);
        }
    }
}

public class Level2Support : SupportHandler
{
    public override void Handle(SupportTicket ticket)
    {
        if (ticket.Severity == 2)
            Console.WriteLine($"  [L2 Support] Resolved ticket {ticket.Id}: {ticket.Issue}");
        else
        {
            Console.WriteLine($"  [L2 Support] Severity {ticket.Severity} — escalating to engineering...");
            Next?.Handle(ticket);
        }
    }
}

public class EngineeringTeam : SupportHandler
{
    public override void Handle(SupportTicket ticket)
    {
        if (ticket.Severity == 3)
            Console.WriteLine($"  [Engineering] Fixed ticket {ticket.Id}: {ticket.Issue}");
        else
        {
            Console.WriteLine($"  [Engineering] CRITICAL — paging on-call team!");
            Next?.Handle(ticket);
        }
    }
}

public class OnCallTeam : SupportHandler
{
    public override void Handle(SupportTicket ticket)
    {
        Console.WriteLine($"  [On-Call] ALL HANDS on deck for {ticket.Id}: {ticket.Issue} 🚨");
    }
}

public static class ChainOfResponsibilityDemo
{
    public static void Run()
    {
        Console.WriteLine("\n=== CHAIN OF RESPONSIBILITY PATTERN ===");
        Console.WriteLine("Goal: Pass requests along a handler chain until one handles it.\n");

        // Build the chain
        var l1 = new Level1Support();
        l1.SetNext(new Level2Support())
          .SetNext(new EngineeringTeam())
          .SetNext(new OnCallTeam());

        var tickets = new[]
        {
            new SupportTicket { Id = "T-001", Issue = "Password reset",       Severity = 1 },
            new SupportTicket { Id = "T-002", Issue = "Feature not working",  Severity = 2 },
            new SupportTicket { Id = "T-003", Issue = "Data corruption bug",  Severity = 3 },
            new SupportTicket { Id = "T-004", Issue = "Complete outage!",     Severity = 4 },
        };

        foreach (var ticket in tickets)
        {
            Console.WriteLine($"\n  Ticket {ticket.Id} (Severity {ticket.Severity}):");
            l1.Handle(ticket);
        }
    }
}
