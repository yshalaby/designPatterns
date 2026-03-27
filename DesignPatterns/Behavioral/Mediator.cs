namespace DesignPatterns.Behavioral;

/// <summary>
/// MEDIATOR PATTERN
/// Defines an object that encapsulates how a set of objects interact.
/// Promotes loose coupling by preventing objects from referring to each other explicitly.
/// Use case: chat rooms, air traffic control, UI form coordination, microservice bus.
/// </summary>

// Mediator interface
public interface IChatMediator
{
    void Register(ChatUser user);
    void SendMessage(string message, ChatUser sender, string? targetUser = null);
}

// Concrete Mediator
public class ChatRoom : IChatMediator
{
    private readonly Dictionary<string, ChatUser> _users = new();
    private readonly List<string> _messageLog = new();

    public void Register(ChatUser user)
    {
        _users[user.Name] = user;
        Console.WriteLine($"  [ChatRoom] {user.Name} joined the room.");
    }

    public void SendMessage(string message, ChatUser sender, string? targetUser = null)
    {
        var logEntry = $"{sender.Name}: {message}";
        _messageLog.Add(logEntry);

        if (targetUser is not null)
        {
            // Direct message
            if (_users.TryGetValue(targetUser, out var target))
            {
                Console.WriteLine($"  [DM] {sender.Name} → {targetUser}: {message}");
                target.Receive(message, sender.Name, isDirect: true);
            }
            else
                Console.WriteLine($"  [ChatRoom] User '{targetUser}' not found.");
        }
        else
        {
            // Broadcast to all except sender
            Console.WriteLine($"  [Broadcast] {sender.Name}: {message}");
            foreach (var (name, user) in _users)
                if (name != sender.Name)
                    user.Receive(message, sender.Name, isDirect: false);
        }
    }

    public int MessageCount => _messageLog.Count;
}

// Colleague — does not reference other colleagues directly
public class ChatUser
{
    public string Name { get; }
    private readonly IChatMediator _mediator;

    public ChatUser(string name, IChatMediator mediator)
    {
        Name = name;
        _mediator = mediator;
    }

    public void Send(string message, string? to = null) =>
        _mediator.SendMessage(message, this, to);

    public void Receive(string message, string from, bool isDirect)
    {
        var prefix = isDirect ? "[DM]" : "[Broadcast]";
        Console.WriteLine($"    {prefix} {Name} received from {from}: \"{message}\"");
    }
}

public static class MediatorDemo
{
    public static void Run()
    {
        Console.WriteLine("\n=== MEDIATOR PATTERN ===");
        Console.WriteLine("Goal: Centralize complex communications between objects.\n");

        var room  = new ChatRoom();
        var alice = new ChatUser("Alice", room);
        var bob   = new ChatUser("Bob",   room);
        var carol = new ChatUser("Carol", room);

        room.Register(alice);
        room.Register(bob);
        room.Register(carol);

        Console.WriteLine();
        alice.Send("Hello everyone!");
        Console.WriteLine();
        bob.Send("Hey Alice, welcome!", to: "Alice");
        Console.WriteLine();
        carol.Send("What are we building today?");

        Console.WriteLine($"\n  Total messages logged: {room.MessageCount}");
    }
}
