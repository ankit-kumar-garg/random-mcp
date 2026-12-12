using Microsoft.Extensions.AI;
using ModelContextProtocol;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using System.ComponentModel;

/// <summary>
/// Demonstrates the two "server asks the client" features:
///   - Elicitation: the server asks the USER a question in the middle of a tool call (a form in the client UI).
///   - Sampling:    the server asks the CLIENT'S AI MODEL to generate text (no API key needed on the server).
/// Both are optional client capabilities, so the tool checks for them and falls back gracefully.
/// </summary>
[McpServerToolType]
internal class DiceTools(IRandomService random)
{
    /// <summary>The form shown to the user. The SDK builds the elicitation schema from these properties.</summary>
    public sealed class DiceRequest
    {
        [Description("How many dice to roll (1-10)")]
        public int Count { get; set; } = 2;

        [Description("Sides on each die (2-100)")]
        public int Sides { get; set; } = 6;
    }

    [McpServerTool(Name = "roll_dice")]
    [Description("Rolls dice for a game. Asks the user how many dice and how many sides, then narrates the result.")]
    public async Task<string> RollDice(McpServer server, CancellationToken cancellationToken)
    {
        int count = 2, sides = 6;
        var notes = new List<string>();

        // ---- 1. Elicitation: ask the user (server -> client request "elicitation/create") ----
        if (server.ClientCapabilities?.Elicitation is not null)
        {
            ElicitResult<DiceRequest> answer = await server.ElicitAsync<DiceRequest>(
                "How many dice should I roll, and how many sides should they have?",
                cancellationToken: cancellationToken);

            if (!answer.IsAccepted || answer.Content is null)
            {
                return $"The user chose not to roll (action: {answer.Action}).";
            }

            count = answer.Content.Count;
            sides = answer.Content.Sides;
        }
        else
        {
            notes.Add("(This client doesn't support elicitation, so I used the default 2d6.)");
        }

        if (count is < 1 or > 10) throw new McpException($"Count must be between 1 and 10 (got {count}).");
        if (sides is < 2 or > 100) throw new McpException($"Sides must be between 2 and 100 (got {sides}).");

        int[] rolls = Enumerable.Range(0, count).Select(_ => random.Next(1, sides + 1)).ToArray();
        string result = $"Rolled {count}d{sides}: {string.Join(", ", rolls)} (total {rolls.Sum()})";

        // ---- 2. Sampling: ask the client's LLM (server -> client request "sampling/createMessage") ----
        // DEPRECATED as of MCP spec 2026-07-28 (SEP-2577) and may be removed. Kept here only as a learning demo;
        // don't build new features on it.
#pragma warning disable MCP9005
        if (server.ClientCapabilities?.Sampling is not null)
        {
            ChatResponse narration = await server.SampleAsync(
                [new ChatMessage(ChatRole.User,
                    $"You are a dramatic board-game narrator. In ONE short sentence, narrate this dice roll: {result}")],
                new ChatOptions { MaxOutputTokens = 100 },
                cancellationToken: cancellationToken);

            result += $"\nNarrator: {narration.Text}";
        }
        else
        {
            notes.Add("(This client doesn't support sampling, so there's no narration.)");
        }
#pragma warning restore MCP9005

        return notes.Count == 0 ? result : result + "\n" + string.Join("\n", notes);
    }
}
