/// <summary>
/// Business logic for random numbers. Knows nothing about MCP — like a service behind an API controller.
/// </summary>
public interface IRandomService
{
    int Next(int min, int max);
}

internal sealed class RandomService : IRandomService
{
    public int Next(int min, int max)
    {
        if (min >= max)
        {
            // Thrown exceptions are returned to the AI as a tool error, so make the message actionable.
            throw new ArgumentException($"'min' ({min}) must be less than 'max' ({max}).");
        }

        return Random.Shared.Next(min, max);
    }
}
