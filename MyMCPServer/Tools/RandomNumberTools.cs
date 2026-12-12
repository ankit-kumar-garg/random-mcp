using Microsoft.Extensions.Logging;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using System.ComponentModel;

/// <summary>
/// MCP tools — the equivalent of an API controller. Thin: it describes itself to the AI
/// and delegates the real work to an injected service.
/// </summary>
[McpServerToolType]
internal class RandomNumberTools(IRandomService random, ILogger<RandomNumberTools> logger)
{
    [McpServerTool]
    [Description("Generates a random number between the specified minimum and maximum values.")]
    public int GetRandomNumber(
        [Description("Minimum value (inclusive)")] int min = 0,
        [Description("Maximum value (exclusive)")] int max = 100)
    {
        logger.LogInformation("get_random_number called with min={Min}, max={Max}", min, max);
        try
        {
            return random.Next(min, max);
        }
        catch (ArgumentException ex)
        {
            // Like a controller mapping a domain error to 400 Bad Request:
            // McpException messages are sent to the AI; other exceptions are hidden behind a generic error.
            throw new McpException(ex.Message);
        }
    }
}
