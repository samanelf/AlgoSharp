using System.Runtime.CompilerServices;
using Microsoft.Extensions.AI;

namespace AlgoSharp.Agents.Ep01;

// A fake "model" that replays fixed replies, so the demo runs with no AI at all.
// It shows exactly what the loop does. It says nothing about how a real model behaves.
public sealed class ScriptedChatClient(params ChatMessage[] replies) : IChatClient
{
    private int _next;

    public Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        var reply = _next < replies.Length
            ? replies[_next++]
            : new ChatMessage(ChatRole.Assistant, [new FunctionCallContent($"c{_next++}", "get_order", new Dictionary<string, object?> { ["orderId"] = 1042 })]);
        return Task.FromResult(new ChatResponse(reply));
    }

    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var response = await GetResponseAsync(messages, options, cancellationToken);
        foreach (var update in response.ToChatResponseUpdates())
            yield return update;
    }

    public object? GetService(Type serviceType, object? serviceKey = null) => null;
    public void Dispose() { }

    // What a good run looks like: two tool calls, then an answer.
    public static ScriptedChatClient OrderDeskDemo() => new(
        new ChatMessage(ChatRole.Assistant, [new FunctionCallContent("c1", "get_order", new Dictionary<string, object?> { ["orderId"] = 1042 })]),
        new ChatMessage(ChatRole.Assistant, [new FunctionCallContent("c2", "get_refund_policy", new Dictionary<string, object?>())]),
        new ChatMessage(ChatRole.Assistant,
            "Your order 1042 (ceramic mug set, $34.90) was delivered on 2026-12-01, so it's within the 30-day window " +
            "for damaged items. I've passed your refund request to our support team; a person will review it and confirm."));

    // A "model" that never stops asking for tools: shows why the step limit matters.
    public static ScriptedChatClient NeverStops() => new();
}
