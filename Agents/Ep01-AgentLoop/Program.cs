using AlgoSharp.Agents.Ep01;
using Microsoft.Extensions.AI;
using OllamaSharp;

// AlgoSharp Agents, Episode 1: An agent is just a loop.
//
//   dotnet run                      -> scripted demo (no model needed)
//   dotnet run -- --ollama llama3.2 -> a real local model through Ollama (http://localhost:11434)

const string SystemPrompt =
    "You are OrderDesk, a support assistant for an online shop. " +
    "Use the tools to look things up. Never promise a refund: refunds are reviewed by a human.";
const string Question = "Where's my order #1042? It arrived broken. I want a refund.";

IList<AIFunction> tools =
[
    AIFunctionFactory.Create(OrderDeskTools.GetOrder, "get_order"),
    AIFunctionFactory.Create(OrderDeskTools.GetRefundPolicy, "get_refund_policy"),
];

int i = Array.IndexOf(args, "--ollama");
if (i >= 0)
{
    string model = i + 1 < args.Length ? args[i + 1] : "llama3.2";
    Console.WriteLine($"== Real model: {model} via Ollama ==\n");
    IChatClient ollama = new OllamaApiClient(new Uri("http://localhost:11434"), model);
    Console.WriteLine(await AgentLoop.RunAsync(ollama, tools, SystemPrompt, Question, log: Console.WriteLine));
    return;
}

Console.WriteLine("== Demo 1: the agent loop (scripted model) ==\n");
Console.WriteLine($"User: {Question}\n");
string answer = await AgentLoop.RunAsync(ScriptedChatClient.OrderDeskDemo(), tools, SystemPrompt, Question, log: Console.WriteLine);
Console.WriteLine($"\nOrderDesk: {answer}\n");

Console.WriteLine("== Demo 2: a model that never stops (step limit = 3) ==\n");
Console.WriteLine(await AgentLoop.RunAsync(ScriptedChatClient.NeverStops(), tools, SystemPrompt, Question, maxSteps: 3, log: Console.WriteLine));

Console.WriteLine("\nTip: run with --ollama llama3.2 to use a real local model.");
