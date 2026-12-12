using ModelContextProtocol.Server;
using System.ComponentModel;

/// <summary>
/// Sample MCP tools for demonstration purposes.
/// These tools can be invoked by MCP clients to perform various operations.
/// </summary>
internal class RandomNumberTools
{
    [McpServerTool]
    [Description("Generates a random number between the specified minimum and maximum values.")]
    public int GetRandomNumber(
        [Description("Minimum value (inclusive)")] int min = 0,
        [Description("Maximum value (exclusive)")] int max = 100)
    {
        return Random.Shared.Next(min, max);
    }


    [McpServerTool]
    [Description("Describes random weather in the provided city.")]
    public string GetCityWeather([Description("The name of the city for which to get weather information.")] string city)
    {
        // Placeholder implementation - replace with actual weather API call
        return $"The weather in {city} is currently sunny.";
    }
}
