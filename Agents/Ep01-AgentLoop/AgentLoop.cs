using Microsoft.Extensions.AI;

namespace AlgoSharp.Agents.Ep01;

// The whole idea of Episode 1: an agent is a loop.
//   1. Ask the model what to do next.
//   2. If it asks for tools, OUR code runs them and adds the results.
//   3. If it doesn't, it's done.
//   4. Never loop forever: there's a step limit (the "base case").
public static class AgentLoop
{
    public static async Task<string> RunAsync(
        IChatClient client,
        IList<AIFunction> tools,
        string systemPrompt,
        string question,
        int maxSteps = 6,
        Action<string>? log = null)
    {
        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, systemPrompt),
            new(ChatRole.User, question),
        };
        var options = new ChatOptions { Tools = [.. tools] };

        for (int step = 1; step <= maxSteps; step++)
        {
            ChatResponse response = await client.GetResponseAsync(messages, options);
            messages.AddMessages(response);

            var calls = response.Messages
                .SelectMany(m => m.Contents)
                .OfType<FunctionCallContent>()
                .ToList();

            if (calls.Count == 0)                   // stop condition 1: the model is done
            {
                log?.Invoke($"step {step}: final answer");
                return response.Text;
            }

            foreach (var call in calls)             // the model only ASKED. We decide and run.
            {
                var args = call.Arguments is null ? "" : string.Join(", ", call.Arguments.Select(a => $"{a.Key}={a.Value}"));
                log?.Invoke($"step {step}: model asks for {call.Name}({args})");

                var tool = tools.FirstOrDefault(t => t.Name == call.Name);
                object? result = tool is null
                    ? $"Error: unknown tool '{call.Name}'."
                    : await tool.InvokeAsync(new AIFunctionArguments(call.Arguments ?? new Dictionary<string, object?>()));

                log?.Invoke($"         result: {result}");
                messages.Add(new ChatMessage(ChatRole.Tool, [new FunctionResultContent(call.CallId, result)]));
            }
        }

        return $"Stopped: reached the limit of {maxSteps} steps.";   // stop condition 2: budget
    }
}
