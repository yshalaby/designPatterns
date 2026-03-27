namespace DesignPatterns.Creational;

/// <summary>
/// SINGLETON PATTERN
/// Ensures a class has only ONE instance and provides a global access point to it.
/// Use case: configuration manager, logger, database connection pool.
/// </summary>
public sealed class DatabaseConnection
{
    private static DatabaseConnection? _instance;
    private static readonly object _lock = new();
    private int _queryCount = 0;

    // Private constructor prevents external instantiation
    private DatabaseConnection()
    {
        Console.WriteLine("  [Singleton] Database connection established.");
    }

    public static DatabaseConnection Instance
    {
        get
        {
            // Double-checked locking — thread-safe lazy initialization
            if (_instance is null)
            {
                lock (_lock)
                {
                    _instance ??= new DatabaseConnection();
                }
            }
            return _instance;
        }
    }

    public string Query(string sql)
    {
        _queryCount++;
        return $"  [Singleton] Query #{_queryCount} executed: {sql}";
    }

    public int QueryCount => _queryCount;
}

public static class SingletonDemo
{
    public static void Run()
    {
        Console.WriteLine("\n=== SINGLETON PATTERN ===");
        Console.WriteLine("Goal: Only one instance exists no matter how many times you request it.\n");

        var conn1 = DatabaseConnection.Instance;
        var conn2 = DatabaseConnection.Instance;

        Console.WriteLine(conn1.Query("SELECT * FROM Users"));
        Console.WriteLine(conn2.Query("SELECT * FROM Orders"));

        Console.WriteLine($"\n  Same instance? {ReferenceEquals(conn1, conn2)}");
        Console.WriteLine($"  Total queries via both references: {conn1.QueryCount}");
    }
}
