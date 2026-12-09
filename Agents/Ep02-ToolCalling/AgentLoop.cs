using Microsoft.Extensions.AI;

namespace AlgoSharp.Agents.Ep02;

// Episode 1's loop, plus an error policy:
//   - an error message is information: the model may fix its call and retry once
//   - the same tool failing twice in a row -> stop and hand over to a person
public static class AgentLoop
{
    public static async Task<string> RunAsync(IChatClient client, IList<AIFunction> tools, List<ChatMessage> messages,
        ChatOptions? options = null, int maxSteps = 6, Action<string>? log = null)
    {
        options ??= new ChatOptions();
        options.Tools = [.. tools];
        var failures = new Dictionary<string, int>();

        for (int step = 1; step <= maxSteps; step++)
        {
            var response = await client.GetResponseAsync(messages, options);
            messages.AddMessages(response);
            var calls = response.Messages.SelectMany(m => m.Contents).OfType<FunctionCallContent>().ToList();
            if (calls.Count == 0) return response.Text;

            foreach (var call in calls)
            {
                log?.Invoke($"step {step}: {call.Name}({string.Join(", ", (call.Arguments ?? new Dictionary<string, object?>()).Select(a => $"{a.Key}={a.Value}"))})");
                var tool = tools.FirstOrDefault(t => t.Name == call.Name);
                string result = tool is null
                    ? $"Error: there is no tool named '{call.Name}'. Available: {string.Join(", ", tools.Select(t => t.Name))}."
                    : (await tool.InvokeAsync(new AIFunctionArguments(call.Arguments ?? new Dictionary<string, object?>())))?.ToString() ?? "";
                log?.Invoke($"        -> {result}");

                if (result.StartsWith("Error"))
                {
                    failures[call.Name] = failures.GetValueOrDefault(call.Name) + 1;
                    if (failures[call.Name] >= 2)
                        return $"Stopped: {call.Name} failed twice. Handing this conversation to a person.";
                }
                else failures[call.Name] = 0;

                messages.Add(new ChatMessage(ChatRole.Tool, [new FunctionResultContent(call.CallId, result)]));
            }
        }
        return $"Stopped: reached {maxSteps} steps.";
    }
}
