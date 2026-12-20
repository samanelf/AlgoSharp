using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using OllamaSharp;

// AlgoSharp Agents, Episode 4: MCP.
// This program is the HOST. It starts the OrderDesk MCP server as a child process (stdio)
// and talks to it through an MCP CLIENT.

var serverProject = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../OrderDesk.McpServer"));

await using var client = await McpClient.CreateAsync(new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "OrderDesk",
    Command = "dotnet",
    Arguments = ["run", "--project", serverProject, "--verbosity", "quiet"],   // stdout must carry only MCP messages
    // The host knows who is signed in. It hands that to the server as trusted configuration.
    EnvironmentVariables = new Dictionary<string, string?> { ["ORDERDESK_CUSTOMER_ID"] = "1" },
}));

Section("1. Connected");
Console.WriteLine($"server: {client.ServerInfo.Name} {client.ServerInfo.Version}");
Console.WriteLine($"protocol: {client.NegotiatedProtocolVersion}");

Section("2. Discovery: what does this server offer?");
var tools = await client.ListToolsAsync();
foreach (var t in tools)
    Console.WriteLine($"tool      {t.Name}  (readOnly hint: {t.ProtocolTool.Annotations?.ReadOnlyHint})  {t.Description}");
foreach (var r in await client.ListResourcesAsync())
    Console.WriteLine($"resource  {r.Uri}  {r.Name}");
foreach (var p in await client.ListPromptsAsync())
    Console.WriteLine($"prompt    {p.Name}");

Section("3. Calls: allowed, other customer's order, bad input");
await Call("search_orders", new() { });
await Call("get_order", new() { ["orderId"] = 1042 });
await Call("get_order", new() { ["orderId"] = 1043 });          // customer 2's order: same answer as "missing"
await Call("search_orders", new() { ["status"] = "Lost" });     // isError: the model can correct this

Section("4. Read a resource (context, not an action)");
var policy = await client.ReadResourceAsync("orderdesk://policies/refunds");
foreach (var c in policy.Contents.OfType<TextResourceContents>()) Console.WriteLine(c.Text);

// 5. The host decides which tools the model may see. An annotation is a hint, not a guarantee.
string[] allowed = ["search_orders", "get_order"];
var exposed = tools.Where(t => allowed.Contains(t.Name)).ToList();

var model = args.SkipWhile(a => a != "--ollama").Skip(1).FirstOrDefault();
if (model is not null)
{
    Section($"5. A real model ({model}) using the MCP tools");
    IChatClient chat = new ChatClientBuilder(new OllamaApiClient(new Uri("http://localhost:11434"), model))
        .UseFunctionInvocation()                                   // runs the tool loop from Episode 1 for us
        .Build();
    var reply = await chat.GetResponseAsync(
        "What's the status of my mug order?",
        new ChatOptions { Tools = [.. exposed] });                 // McpClientTool is an AIFunction
    Console.WriteLine(reply.Text);
}
else Console.WriteLine("\n(Add --ollama llama3.2 to let a local model use these tools.)");

async Task Call(string name, Dictionary<string, object?> args)
{
    var result = await client.CallToolAsync(name, args);
    var text = string.Join(" | ", result.Content.OfType<TextContentBlock>().Select(b => b.Text));
    Console.WriteLine($"{name}({string.Join(", ", args.Select(a => $"{a.Key}: {a.Value}"))}) -> {(result.IsError == true ? "ERROR " : "")}{text}");
}

static void Section(string title) => Console.WriteLine($"\n== {title} ==");
