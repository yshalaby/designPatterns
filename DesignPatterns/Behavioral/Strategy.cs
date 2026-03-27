namespace DesignPatterns.Behavioral;

/// <summary>
/// STRATEGY PATTERN
/// Defines a family of algorithms, encapsulates each one, and makes them interchangeable.
/// The algorithm varies independently from clients that use it.
/// Use case: sorting, compression, payment methods, routing algorithms.
/// </summary>

// Strategy interface
public interface ISortStrategy<T>
{
    void Sort(List<T> data);
    string Name { get; }
}

// Concrete strategies
public class BubbleSortStrategy<T> : ISortStrategy<T> where T : IComparable<T>
{
    public string Name => "Bubble Sort";

    public void Sort(List<T> data)
    {
        for (int i = 0; i < data.Count - 1; i++)
            for (int j = 0; j < data.Count - i - 1; j++)
                if (data[j].CompareTo(data[j + 1]) > 0)
                    (data[j], data[j + 1]) = (data[j + 1], data[j]);
    }
}

public class QuickSortStrategy<T> : ISortStrategy<T> where T : IComparable<T>
{
    public string Name => "Quick Sort";

    public void Sort(List<T> data) => QuickSort(data, 0, data.Count - 1);

    private void QuickSort(List<T> data, int low, int high)
    {
        if (low < high)
        {
            int pivot = Partition(data, low, high);
            QuickSort(data, low, pivot - 1);
            QuickSort(data, pivot + 1, high);
        }
    }

    private int Partition(List<T> data, int low, int high)
    {
        var pivot = data[high];
        int i = low - 1;
        for (int j = low; j < high; j++)
            if (data[j].CompareTo(pivot) <= 0)
                (data[++i], data[j]) = (data[j], data[i]);
        (data[i + 1], data[high]) = (data[high], data[i + 1]);
        return i + 1;
    }
}

public class LinqSortStrategy<T> : ISortStrategy<T> where T : IComparable<T>
{
    public string Name => "LINQ Sort";
    public void Sort(List<T> data)
    {
        var sorted = data.OrderBy(x => x).ToList();
        data.Clear();
        data.AddRange(sorted);
    }
}

// Context — uses a strategy
public class DataSorter<T> where T : IComparable<T>
{
    private ISortStrategy<T> _strategy;

    public DataSorter(ISortStrategy<T> strategy) => _strategy = strategy;

    // Strategy can be swapped at runtime
    public void SetStrategy(ISortStrategy<T> strategy) => _strategy = strategy;

    public List<T> Sort(IEnumerable<T> input)
    {
        var data = input.ToList();
        _strategy.Sort(data);
        Console.WriteLine($"  [{_strategy.Name}] Result: [{string.Join(", ", data)}]");
        return data;
    }
}

public static class StrategyDemo
{
    public static void Run()
    {
        Console.WriteLine("\n=== STRATEGY PATTERN ===");
        Console.WriteLine("Goal: Swap algorithms at runtime without changing the client.\n");

        var numbers = new[] { 64, 34, 25, 12, 22, 11, 90 };

        var sorter = new DataSorter<int>(new BubbleSortStrategy<int>());
        sorter.Sort(numbers);

        sorter.SetStrategy(new QuickSortStrategy<int>());
        sorter.Sort(numbers);

        sorter.SetStrategy(new LinqSortStrategy<int>());
        sorter.Sort(numbers);
    }
}
