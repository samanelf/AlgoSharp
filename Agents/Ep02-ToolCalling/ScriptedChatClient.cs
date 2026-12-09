using System.Runtime.CompilerServices;
using Microsoft.Extensions.AI;

namespace AlgoSharp.Agents.Ep02;

// A fake model that replays fixed replies, so the demos run offline.
public sealed class ScriptedChatClient(params ChatMessage[] replies) : IChatClient
{
    private int _next;
    public Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
        => Task.FromResult(new ChatResponse(_next < replies.Length ? replies[_next++] : new ChatMessage(ChatRole.Assistant, "(script ended)")));

    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        foreach (var u in (await GetResponseAsync(messages, options, cancellationToken)).ToChatResponseUpdates()) yield return u;
    }
    public object? GetService(Type serviceType, object? serviceKey = null) => null;
    public void Dispose() { }

    static ChatMessage Call(string id, string name, Dictionary<string, object?> args) => new(ChatRole.Assistant, [new FunctionCallContent(id, name, args)]);

    // The model types the wrong order number, reads the error, and fixes it.
    public static ScriptedChatClient FixesItsMistake() => new(
        Call("c1", "get_order", new() { ["orderId"] = 10420 }),
        Call("c2", "get_order", new() { ["orderId"] = 1042 }),
        Call("c3", "request_refund_review", new() { ["orderId"] = 1042, ["reason"] = "arrived broken" }),
        new ChatMessage(ChatRole.Assistant, "Found it: order 1042, ceramic mug set. I've opened refund request RF-1042-01; a person from our team will review it."));

    // The model keeps sending the same bad call: the error policy stops it.
    public static ScriptedChatClient RepeatsItsMistake() => new(
        Call("c1", "get_order", new() { ["orderId"] = 99 }),
        Call("c2", "get_order", new() { ["orderId"] = 99 }));
}
