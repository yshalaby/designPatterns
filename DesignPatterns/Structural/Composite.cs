namespace DesignPatterns.Structural;

/// <summary>
/// COMPOSITE PATTERN
/// Composes objects into tree structures and treats individual objects
/// and compositions uniformly.
/// Use case: file system (files & folders), UI component trees, org charts.
/// </summary>

// Component — the common interface
public abstract class FileSystemItem
{
    protected readonly string Name;
    protected FileSystemItem(string name) => Name = name;

    public abstract long GetSize();
    public abstract void Display(int indent = 0);
}

// Leaf — no children
public class FileItem : FileSystemItem
{
    private readonly long _sizeBytes;

    public FileItem(string name, long sizeBytes) : base(name)
        => _sizeBytes = sizeBytes;

    public override long GetSize() => _sizeBytes;

    public override void Display(int indent = 0)
    {
        Console.WriteLine($"{new string(' ', indent * 2)}📄 {Name} ({_sizeBytes:N0} bytes)");
    }
}

// Composite — can hold children
public class FolderItem : FileSystemItem
{
    private readonly List<FileSystemItem> _children = new();

    public FolderItem(string name) : base(name) { }

    public FolderItem Add(FileSystemItem item) { _children.Add(item); return this; }
    public void Remove(FileSystemItem item)    => _children.Remove(item);

    public override long GetSize() => _children.Sum(c => c.GetSize());

    public override void Display(int indent = 0)
    {
        Console.WriteLine($"{new string(' ', indent * 2)}📁 {Name}/ ({GetSize():N0} bytes)");
        foreach (var child in _children)
            child.Display(indent + 1);
    }
}

public static class CompositeDemo
{
    public static void Run()
    {
        Console.WriteLine("\n=== COMPOSITE PATTERN ===");
        Console.WriteLine("Goal: Treat files and folders uniformly via a common interface.\n");

        var root = new FolderItem("project")
            .Add(new FileItem("README.md",     2_048))
            .Add(new FileItem(".gitignore",      512))
            .Add(new FolderItem("src")
                .Add(new FileItem("Program.cs", 4_096))
                .Add(new FolderItem("Services")
                    .Add(new FileItem("UserService.cs",  8_192))
                    .Add(new FileItem("OrderService.cs", 6_144))))
            .Add(new FolderItem("tests")
                .Add(new FileItem("UserTests.cs",  3_072))
                .Add(new FileItem("OrderTests.cs", 2_560)));

        root.Display();
        Console.WriteLine($"\n  Total project size: {root.GetSize():N0} bytes");
    }
}
