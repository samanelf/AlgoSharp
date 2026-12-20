using System.ComponentModel;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace AlgoSharp.Agents.Ep04.Server;

public sealed record Caller(int CustomerId);
public sealed record Order(int Id, int CustomerId, string Item, decimal Price, string Status);

public static class Shop
{
    public static readonly Order[] Orders =
    [
        new(1042, 1, "Ceramic mug set", 34.90m, "Delivered"),
        new(1047, 1, "Notebook (A5)", 6.50m, "Shipped"),
        new(1043, 2, "Desk lamp", 49.00m, "Shipped"),
    ];
}

// The same business rules as Episode 3. MCP changes the connection, not the access decision.
[McpServerToolType]
public sealed class OrderTools(Caller caller)
{
    [McpServerTool(Name = "search_orders", ReadOnly = true, Idempotent = true)]
    [Description("Lists the signed-in customer's orders, newest first. Optional status filter: Pending, Shipped, Delivered.")]
    public string[] SearchOrders(
        [Description("Optional status filter.")] string? status = null)
    {
        if (status is not null && status is not ("Pending" or "Shipped" or "Delivered"))
            throw new McpException($"Unknown status '{status}'. Use Pending, Shipped or Delivered, or leave it empty.");   // isError: the model can fix this

        return Shop.Orders
            .Where(o => o.CustomerId == caller.CustomerId)            // scope from the caller, not from the request
            .Where(o => status is null || o.Status == status)
            .OrderByDescending(o => o.Id)
            .Select(o => $"{o.Id}: {o.Item}, {o.Status}")             // only the fields the next step needs
            .ToArray();
    }

    [McpServerTool(Name = "get_order", ReadOnly = true, Idempotent = true)]
    [Description("Gets one of the signed-in customer's orders by its order ID.")]
    public string GetOrder([Description("The order ID, for example 1042.")] int orderId)
    {
        var o = Shop.Orders.FirstOrDefault(x => x.Id == orderId && x.CustomerId == caller.CustomerId);
        if (o is null)
            throw new McpException($"Order {orderId} not found for this customer.");   // same answer for "missing" and "not yours"
        return $"Order {o.Id}: {o.Item}, ${o.Price}, {o.Status}";
    }
}

// Context the host can READ (a resource), instead of an action the model REQUESTS (a tool).
[McpServerResourceType]
public sealed class PolicyResources
{
    [McpServerResource(UriTemplate = "orderdesk://policies/refunds", Name = "Refund policy", MimeType = "text/plain")]
    [Description("OrderDesk's current refund policy.")]
    public static string RefundPolicy() =>
        "Delivered orders can be refunded within 30 days. Refunds are drafted by the agent and approved by a support person.";
}

// A reusable message template (a prompt) the user can pick in the host.
[McpServerPromptType]
public sealed class SupportPrompts
{
    [McpServerPrompt(Name = "summarize_orders")]
    [Description("Asks for a short, friendly summary of the customer's orders.")]
    public static string SummarizeOrders() =>
        "Use search_orders, then summarize the customer's orders in two short sentences. Do not invent orders.";
}
