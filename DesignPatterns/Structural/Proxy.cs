namespace DesignPatterns.Structural;

/// <summary>
/// PROXY PATTERN
/// Provides a surrogate that controls access to another object.
/// Types: Virtual (lazy load), Protection (access control), Caching, Logging.
/// Use case: lazy-loading images, API rate limiting, access control, caching.
/// </summary>

public interface IDataService
{
    string GetUserData(string userId);
}

// Real heavyweight service (expensive to call)
public class DataService : IDataService
{
    public string GetUserData(string userId)
    {
        Console.WriteLine($"  [DataService] Fetching from database for user: {userId}");
        Thread.Sleep(50); // simulate DB latency
        return $"{{id:{userId}, name:'User {userId}', email:'user{userId}@example.com'}}";
    }
}

// CACHING + LOGGING PROXY
public class DataServiceProxy : IDataService
{
    private readonly DataService _real = new();
    private readonly Dictionary<string, string> _cache = new();
    private readonly string _callerRole;

    public DataServiceProxy(string callerRole) => _callerRole = callerRole;

    public string GetUserData(string userId)
    {
        // Protection: only admins can fetch other users' data
        if (_callerRole != "admin" && userId != "self")
        {
            Console.WriteLine($"  [Proxy] ACCESS DENIED: role '{_callerRole}' cannot fetch user '{userId}'");
            return string.Empty;
        }

        // Caching
        if (_cache.TryGetValue(userId, out var cached))
        {
            Console.WriteLine($"  [Proxy] Cache HIT for user: {userId}");
            return cached;
        }

        Console.WriteLine($"  [Proxy] Cache MISS — delegating to real service");
        var data = _real.GetUserData(userId);
        _cache[userId] = data;
        return data;
    }
}

public static class ProxyDemo
{
    public static void Run()
    {
        Console.WriteLine("\n=== PROXY PATTERN ===");
        Console.WriteLine("Goal: Control access, add caching/logging without changing the real object.\n");

        var adminProxy = new DataServiceProxy("admin");
        Console.WriteLine("  -- Admin user requests --");
        Console.WriteLine("  " + adminProxy.GetUserData("42"));
        Console.WriteLine("  " + adminProxy.GetUserData("42")); // cache hit
        Console.WriteLine("  " + adminProxy.GetUserData("99"));

        Console.WriteLine("\n  -- Regular user requests --");
        var userProxy = new DataServiceProxy("user");
        Console.WriteLine("  " + userProxy.GetUserData("self"));
        userProxy.GetUserData("99"); // blocked
    }
}
