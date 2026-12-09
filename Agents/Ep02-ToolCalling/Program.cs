using System.Text.Json;
using AlgoSharp.Agents.Ep02;
using Microsoft.Extensions.AI;
using OllamaSharp;

// AlgoSharp Agents, Episode 2: Tool calling. The model only asks.
//   dotnet run                       -> all demos offline (scripted model)
//   dotnet run -- --ollama llama3.2  -> the same tools with a real local model

AIFunction searchOrders = AIFunctionFactory.Create(GoodTools.SearchOrders, "search_orders");
AIFunction getOrder = AIFunctionFactory.Create(GoodTools.GetOrder, "get_order");
AIFunction requestRefund = AIFunctionFactory.Create(GoodTools.RequestRefundReview, "request_refund_review");
AIFunction getAll = AIFunctionFactory.Create(BadTools.GetAllOrders, "get_all_orders");
IList<AIFunction> tools = [searchOrders, getOrder, requestRefund];

int oi = Array.IndexOf(args, "--ollama");
if (oi >= 0)
{
    string model = oi + 1 < args.Length ? args[oi + 1] : "llama3.2";
    IChatClient ollama = new OllamaApiClient(new Uri("http://localhost:11434"), model);
    var msgs = new List<ChatMessage>
    {
        new(ChatRole.System, "You are OrderDesk, a shop support assistant. Use the tools. Never promise a refund: open a refund review instead."),
        new(ChatRole.User, "Hi, I'm Sara (sara.a@example.com). My mug set arrived broken. Can I get a refund?"),
    };
    Console.WriteLine(await AgentLoop.RunAsync(ollama, tools, msgs, log: Console.WriteLine));
    return;
}

// 1. What the model actually sees: name + description + JSON schema, generated from C#.
Console.WriteLine("== 1. The schema AIFunctionFactory generates ==\n");
Console.WriteLine($"name: {searchOrders.Name}\ndescription: {searchOrders.Description}");
Console.WriteLine(JsonSerializer.Serialize(searchOrders.JsonSchema, new JsonSerializerOptions { WriteIndented = true }));

// 2. Bad tool vs good tool: how much lands in the model's context?
Console.WriteLine("\n== 2. Same question, two tools ==\n");
string all = ToText(await getAll.InvokeAsync(new AIFunctionArguments()));
string one = ToText(await searchOrders.InvokeAsync(new AIFunctionArguments { ["customerEmail"] = "sara.a@example.com" }));
Console.WriteLine($"get_all_orders()  -> {all.Length,9:N0} chars (~{all.Length / 4:N0} tokens)");
Console.WriteLine($"search_orders(..) -> {one.Length,9:N0} chars (~{one.Length / 4:N0} tokens)");
Console.WriteLine($"  {one}");

// 3. Errors are information.
Console.WriteLine("\n== 3. An error the model can act on ==\n");
Console.WriteLine(await getOrder.InvokeAsync(new AIFunctionArguments { ["orderId"] = 10420 }));

// 4. The loop with an error policy.
Console.WriteLine("\n== 4. The model fixes its mistake ==\n");
Console.WriteLine(await AgentLoop.RunAsync(ScriptedChatClient.FixesItsMistake(), tools, NewChat(), log: Console.WriteLine));
Console.WriteLine("\n== 5. The model repeats its mistake: the policy stops it ==\n");
Console.WriteLine(await AgentLoop.RunAsync(ScriptedChatClient.RepeatsItsMistake(), tools, NewChat(), log: Console.WriteLine));

// 6. Tool choice modes (what each setting means; a real model is needed to see the effect).
Console.WriteLine("\n== 6. Tool choice modes ==\n");
var modes = new (ChatToolMode Mode, string Meaning)[]
{
    (ChatToolMode.Auto, "Auto: the model decides each turn (the normal case)"),
    (ChatToolMode.RequireAny, "RequireAny: it must call some tool (a step that always needs data)"),
    (ChatToolMode.RequireSpecific("get_order"), "RequireSpecific(\"get_order\"): it must call this one tool"),
    (ChatToolMode.None, "None: text only, no tools this turn"),
};
foreach (var m in modes) Console.WriteLine(m.Meaning);
var readOnlyOptions = new ChatOptions { ToolMode = ChatToolMode.Auto, AllowMultipleToolCalls = true };   // parallel reads are fine
var sideEffectOptions = new ChatOptions { ToolMode = ChatToolMode.Auto, AllowMultipleToolCalls = false }; // one action at a time
Console.WriteLine($"read-only step: parallel={readOnlyOptions.AllowMultipleToolCalls}, side-effect step: parallel={sideEffectOptions.AllowMultipleToolCalls}");

static string ToText(object? o) => o?.ToString() ?? "";
static List<ChatMessage> NewChat() =>
[
    new(ChatRole.System, "You are OrderDesk."),
    new(ChatRole.User, "Order 10420 arrived broken. Refund please."),
];
