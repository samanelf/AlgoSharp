using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using AlgoSharp.Agents.Ep04.Server;

// OrderDesk as an MCP server (stdio).
// stdout is the MESSAGE CHANNEL. Never Console.WriteLine here: logs go to stderr.
var builder = Host.CreateApplicationBuilder(args);
builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);

// Identity comes from the host's trusted configuration (an environment variable it sets
// when it starts this process), never from a tool argument the model can type.
var customerId = int.TryParse(Environment.GetEnvironmentVariable("ORDERDESK_CUSTOMER_ID"), out var id) ? id : 0;
builder.Services.AddSingleton(new Caller(customerId));

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithTools<OrderTools>()
    .WithResources<PolicyResources>()
    .WithPrompts<SupportPrompts>();

await builder.Build().RunAsync();
