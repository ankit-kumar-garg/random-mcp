using ModelContextProtocol.Server;
using System.ComponentModel;

/// <summary>
/// MCP prompts — reusable prompt templates the USER picks in the client (e.g. as a slash command).
/// The client lists them with prompts/list and expands one with prompts/get, passing the arguments.
/// </summary>
[McpServerPromptType]
internal class RandomPrompts
{
    [McpServerPrompt(Name = "pick_for_me")]
    [Description("Fairly pick one option from a list, using the random number tool.")]
    public static string PickForMe(
        [Description("The options to choose from, separated by commas (e.g. 'pizza, sushi, tacos').")] string options)
    {
        string[] items = options.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        string numbered = string.Join("\n", items.Select((item, i) => $"{i}. {item}"));

        return $"""
            Help me choose fairly between these {items.Length} options:

            {numbered}

            Do not pick yourself. Call the get_random_number tool with min=0 and max={items.Length},
            then tell me which option matches the number it returned, and add one fun sentence about it.
            """;
    }
}
