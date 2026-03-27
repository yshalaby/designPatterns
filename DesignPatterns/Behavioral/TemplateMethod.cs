namespace DesignPatterns.Behavioral;

/// <summary>
/// TEMPLATE METHOD PATTERN
/// Defines the skeleton of an algorithm in a base class, deferring some steps to subclasses.
/// Subclasses can override specific steps without changing the algorithm's structure.
/// Use case: data import pipelines, report generation, game loops, HTTP request processing.
/// </summary>

// Abstract class with the template method
public abstract class DataImporter
{
    // Template method — the algorithm skeleton (sealed to prevent override)
    public void Import(string source)
    {
        Console.WriteLine($"\n  [{GetType().Name}] Starting import from: {source}");
        var raw    = ReadData(source);
        var parsed = ParseData(raw);
        Validate(parsed);
        Transform(parsed);
        SaveToDatabase(parsed);
        Console.WriteLine($"  [{GetType().Name}] Import complete. {parsed.Count} records processed.");
    }

    // Steps subclasses MUST implement
    protected abstract List<string> ReadData(string source);
    protected abstract List<Dictionary<string, string>> ParseData(List<string> raw);

    // Steps with default implementations (hooks — subclasses MAY override)
    protected virtual void Validate(List<Dictionary<string, string>> data)
    {
        Console.WriteLine($"  [Base] Validating {data.Count} records...");
    }

    protected virtual void Transform(List<Dictionary<string, string>> data)
    {
        Console.WriteLine($"  [Base] No transformation needed.");
    }

    private void SaveToDatabase(List<Dictionary<string, string>> data)
    {
        Console.WriteLine($"  [Base] Saving {data.Count} records to database.");
    }
}

// Concrete implementation — CSV
public class CsvImporter : DataImporter
{
    protected override List<string> ReadData(string source)
    {
        Console.WriteLine($"  [CSV] Reading CSV file...");
        return new() { "Alice,alice@test.com,30", "Bob,bob@test.com,25" };
    }

    protected override List<Dictionary<string, string>> ParseData(List<string> raw)
    {
        Console.WriteLine($"  [CSV] Parsing comma-separated values...");
        return raw.Select(line =>
        {
            var parts = line.Split(',');
            return new Dictionary<string, string>
                { ["name"] = parts[0], ["email"] = parts[1], ["age"] = parts[2] };
        }).ToList();
    }

    protected override void Transform(List<Dictionary<string, string>> data)
    {
        Console.WriteLine($"  [CSV] Uppercasing names...");
        foreach (var row in data)
            row["name"] = row["name"].ToUpper();
    }
}

// Concrete implementation — JSON
public class JsonImporter : DataImporter
{
    protected override List<string> ReadData(string source)
    {
        Console.WriteLine($"  [JSON] Reading JSON feed...");
        return new() { """{"name":"Carol","email":"carol@test.com","age":35}""" };
    }

    protected override List<Dictionary<string, string>> ParseData(List<string> raw)
    {
        Console.WriteLine($"  [JSON] Parsing JSON objects...");
        // Simplified JSON parse
        return raw.Select(json => new Dictionary<string, string>
        {
            ["name"]  = Extract(json, "name"),
            ["email"] = Extract(json, "email"),
            ["age"]   = Extract(json, "age"),
        }).ToList();
    }

    protected override void Validate(List<Dictionary<string, string>> data)
    {
        base.Validate(data);
        Console.WriteLine($"  [JSON] Extra: validating email format...");
    }

    private static string Extract(string json, string key)
    {
        var marker = $"\"{key}\":\"";
        var start  = json.IndexOf(marker) + marker.Length;
        var end    = json.IndexOf('"', start);
        return json[start..end];
    }
}

public static class TemplateMethodDemo
{
    public static void Run()
    {
        Console.WriteLine("\n=== TEMPLATE METHOD PATTERN ===");
        Console.WriteLine("Goal: Define algorithm skeleton; subclasses fill in the steps.\n");

        new CsvImporter().Import("users.csv");
        new JsonImporter().Import("https://api.example.com/users");
    }
}
