using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

// Two ways to run the same tools:
//   (default)  stdio — the client starts this process and talks over stdin/stdout (how the NuGet package is used)
//   --http     HTTP  — a web server; clients connect to http://localhost:5000/mcp
bool useHttp = args.Contains("--http");
string[] hostArgs = args.Where(a => a != "--http").ToArray();

if (useHttp)
{
    var builder = WebApplication.CreateBuilder(hostArgs);

    // Same DI registrations as a Web API: services first, then the MCP "controllers" (tools).
    builder.Services.AddSingleton<IRandomService, RandomService>();
    builder.Services
        .AddMcpServer()
        // Sessions ON: clients on protocol revisions before 2026-07-28 (e.g. Inspector, VS Code today) declare
        // capabilities like elicitation once at initialize; stateless mode would forget them on the next request.
        .WithHttpTransport(options => options.Stateless = false)
        .WithTools<RandomNumberTools>()
        .WithTools<DiceTools>()
        .WithResources<RandomResources>()
        .WithPrompts<RandomPrompts>();

    var app = builder.Build();

    // Learning aid: log every JSON-RPC message that arrives, so you can see what clients actually send.
    app.Use(async (context, next) =>
    {
        if (HttpMethods.IsPost(context.Request.Method) && context.Request.Path.StartsWithSegments("/mcp"))
        {
            context.Request.EnableBuffering();
            using var reader = new StreamReader(context.Request.Body, leaveOpen: true);
            string body = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;
            app.Logger.LogInformation("MCP request <- {Body}", body);
        }
        await next();
    });

    // The single MCP endpoint (like MapControllers, but one route that dispatches by tool name).
    app.MapMcp("/mcp");

    app.Run("http://localhost:5000");
}
else
{
    var builder = Host.CreateApplicationBuilder(hostArgs);

    // Configure all logs to go to stderr (stdout is used for the MCP protocol messages).
    builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);

    builder.Services.AddSingleton<IRandomService, RandomService>();
    builder.Services
        .AddMcpServer()
        .WithStdioServerTransport()
        .WithTools<RandomNumberTools>()
        .WithTools<DiceTools>()
        .WithResources<RandomResources>()
        .WithPrompts<RandomPrompts>();

    await builder.Build().RunAsync();
}
