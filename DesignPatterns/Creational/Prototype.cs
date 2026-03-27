namespace DesignPatterns.Creational;

/// <summary>
/// PROTOTYPE PATTERN
/// Creates new objects by cloning an existing object (the prototype).
/// Use case: game object spawning, document templates, caching expensive-to-create objects.
/// </summary>

public class GameCharacter : ICloneable
{
    public string Name     { get; set; } = "";
    public int    Health   { get; set; }
    public int    Mana     { get; set; }
    public string Class    { get; set; } = "";
    public List<string> Skills { get; set; } = new();

    // Shallow clone provided by ICloneable — we override for deep copy
    public object Clone() => new GameCharacter
    {
        Name   = Name,
        Health = Health,
        Mana   = Mana,
        Class  = Class,
        Skills = new List<string>(Skills), // deep copy the list
    };

    public override string ToString() =>
        $"  {Name} [{Class}] HP:{Health} MP:{Mana} Skills:[{string.Join(", ", Skills)}]";
}

// Registry that stores named prototypes
public class CharacterRegistry
{
    private readonly Dictionary<string, GameCharacter> _prototypes = new();

    public void Register(string key, GameCharacter prototype) =>
        _prototypes[key] = prototype;

    public GameCharacter Spawn(string key, string newName)
    {
        if (!_prototypes.TryGetValue(key, out var proto))
            throw new KeyNotFoundException($"No prototype: {key}");

        var clone = (GameCharacter)proto.Clone();
        clone.Name = newName;
        return clone;
    }
}

public static class PrototypeDemo
{
    public static void Run()
    {
        Console.WriteLine("\n=== PROTOTYPE PATTERN ===");
        Console.WriteLine("Goal: Clone existing objects instead of constructing from scratch.\n");

        var registry = new CharacterRegistry();

        // Register prototypes once
        registry.Register("warrior", new GameCharacter
        {
            Name = "Warrior-Template", Health = 200, Mana = 50, Class = "Warrior",
            Skills = new() { "Shield Bash", "Charge", "Taunt" }
        });

        registry.Register("mage", new GameCharacter
        {
            Name = "Mage-Template", Health = 80, Mana = 200, Class = "Mage",
            Skills = new() { "Fireball", "Frost Nova", "Teleport" }
        });

        // Spawn instances from prototypes
        var warrior1 = registry.Spawn("warrior", "Thor");
        var warrior2 = registry.Spawn("warrior", "Ares");
        var mage1    = registry.Spawn("mage",    "Merlin");

        // Customize without affecting prototype
        warrior2.Skills.Add("Berserker Rage");

        Console.WriteLine(warrior1);
        Console.WriteLine(warrior2);
        Console.WriteLine(mage1);
    }
}
