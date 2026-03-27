namespace DesignPatterns.Creational;

/// <summary>
/// BUILDER PATTERN
/// Constructs complex objects step-by-step, separating construction from representation.
/// Use case: query builder, HTTP request builder, complex domain object construction.
/// </summary>

// Product
public class HttpRequest
{
    public string Method     { get; init; } = "GET";
    public string Url        { get; init; } = "";
    public Dictionary<string, string> Headers { get; init; } = new();
    public string? Body      { get; init; }
    public int TimeoutMs     { get; init; } = 5000;

    public override string ToString()
    {
        var headers = string.Join(", ", Headers.Select(h => $"{h.Key}:{h.Value}"));
        return $"  {Method} {Url}\n  Headers: [{headers}]\n  Body: {Body ?? "(none)"}\n  Timeout: {TimeoutMs}ms";
    }
}

// Builder
public class HttpRequestBuilder
{
    private string _method  = "GET";
    private string _url     = "";
    private readonly Dictionary<string, string> _headers = new();
    private string? _body;
    private int _timeoutMs  = 5000;

    public HttpRequestBuilder WithMethod(string method)  { _method = method; return this; }
    public HttpRequestBuilder WithUrl(string url)        { _url = url;       return this; }
    public HttpRequestBuilder WithHeader(string key, string value) { _headers[key] = value; return this; }
    public HttpRequestBuilder WithBody(string body)      { _body = body;     return this; }
    public HttpRequestBuilder WithTimeout(int ms)        { _timeoutMs = ms;  return this; }
    public HttpRequestBuilder WithBearerToken(string token) =>
        WithHeader("Authorization", $"Bearer {token}");

    public HttpRequest Build() => new()
    {
        Method    = _method,
        Url       = _url,
        Headers   = new Dictionary<string, string>(_headers),
        Body      = _body,
        TimeoutMs = _timeoutMs,
    };
}

public static class BuilderDemo
{
    public static void Run()
    {
        Console.WriteLine("\n=== BUILDER PATTERN ===");
        Console.WriteLine("Goal: Build complex objects step-by-step with a fluent API.\n");

        var getRequest = new HttpRequestBuilder()
            .WithMethod("GET")
            .WithUrl("https://api.example.com/users")
            .WithHeader("Accept", "application/json")
            .WithBearerToken("my-secret-token")
            .WithTimeout(3000)
            .Build();

        Console.WriteLine("  GET Request:");
        Console.WriteLine(getRequest);

        var postRequest = new HttpRequestBuilder()
            .WithMethod("POST")
            .WithUrl("https://api.example.com/users")
            .WithHeader("Content-Type", "application/json")
            .WithBearerToken("my-secret-token")
            .WithBody("""{"name":"Alice","email":"alice@example.com"}""")
            .Build();

        Console.WriteLine("\n  POST Request:");
        Console.WriteLine(postRequest);
    }
}
