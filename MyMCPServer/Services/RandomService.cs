using System.Collections.Concurrent;

/// <summary>One generated number, kept so it can be exposed as an MCP resource.</summary>
public sealed record RandomDraw(int Value, int Min, int Max, DateTimeOffset At);

/// <summary>
/// Business logic for random numbers. Knows nothing about MCP — like a service behind an API controller.
/// </summary>
public interface IRandomService
{
    int Next(int min, int max);

    /// <summary>Most recent draws, newest first.</summary>
    IReadOnlyList<RandomDraw> GetHistory();
}

internal sealed class RandomService : IRandomService
{
    private const int MaxHistory = 20;
    private readonly ConcurrentQueue<RandomDraw> _history = new();

    public int Next(int min, int max)
    {
        if (min >= max)
        {
            // Thrown exceptions are returned to the AI as a tool error, so make the message actionable.
            throw new ArgumentException($"'min' ({min}) must be less than 'max' ({max}).");
        }

        int value = Random.Shared.Next(min, max);

        _history.Enqueue(new RandomDraw(value, min, max, DateTimeOffset.UtcNow));
        while (_history.Count > MaxHistory && _history.TryDequeue(out _)) { }

        return value;
    }

    public IReadOnlyList<RandomDraw> GetHistory() => _history.Reverse().ToList();
}
