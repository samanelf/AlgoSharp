using System.ComponentModel;
using System.Text.Json;

namespace AlgoSharp.Agents.Ep02;

// A tool has five parts: name, description, parameters, side effects, return value.
// AIFunctionFactory turns the first three into the JSON schema the model sees.

public static class BadTools
{
    // Weak on every part: vague name, vague description, no filter, returns everything.
    [Description("Gets orders.")]
    public static string GetAllOrders() => JsonSerializer.Serialize(OrderStore.Orders);
}

public static class GoodTools
{
    [Description("Searches one customer's orders. Read-only: changes nothing. " +
                 "Returns at most 10 orders, newest first, with stable order IDs.")]
    public static string SearchOrders(
        [Description("The customer's email, e.g. sara.a@example.com. Use email, not name: names are not unique.")] string customerEmail,
        [Description("Optional filter: Pending, Shipped, Delivered or Cancelled.")] string? status = null)
    {
        var customer = OrderStore.Customers.FirstOrDefault(c => c.Email.Equals(customerEmail, StringComparison.OrdinalIgnoreCase));
        if (customer is null)
            return $"Error: no customer with email '{customerEmail}'. Ask the customer to confirm their email address.";

        OrderStatus? filter = null;
        if (status is not null)
        {
            if (!Enum.TryParse<OrderStatus>(status, ignoreCase: true, out var s))
                return $"Error: '{status}' is not a status. Use one of: Pending, Shipped, Delivered, Cancelled.";
            filter = s;
        }

        var rows = OrderStore.Orders
            .Where(o => o.CustomerId == customer.Id && (filter is null || o.Status == filter))
            .OrderByDescending(o => o.PlacedOn).Take(10)
            .Select(o => new { orderId = o.Id, o.Item, o.Price, status = o.Status.ToString(), placedOn = o.PlacedOn });
        return JsonSerializer.Serialize(new { customerId = customer.Id, customer.Name, orders = rows });
    }

    [Description("Gets one order by its ID. Read-only.")]
    public static string GetOrder([Description("The order ID: a number like 1042, not the customer's name.")] int orderId)
    {
        var o = OrderStore.Orders.FirstOrDefault(x => x.Id == orderId);
        return o is null
            ? $"Error: order {orderId} not found. Order IDs in this shop are 4 digits (e.g. 1042). Ask the customer to check the number on their receipt."
            : JsonSerializer.Serialize(new { orderId = o.Id, o.CustomerId, o.Item, o.Price, status = o.Status.ToString(), placedOn = o.PlacedOn });
    }

    // A tool WITH a side effect: the verb in the name and the description say so.
    // (Who may call it, and when a person must approve, is Episode 3.)
    [Description("Opens a refund request for a human to review. SIDE EFFECT: creates a ticket. " +
                 "Does NOT issue the refund. Call once per order.")]
    public static string RequestRefundReview(
        [Description("The order ID, e.g. 1042.")] int orderId,
        [Description("Short reason in the customer's words, e.g. 'arrived broken'.")] string reason)
    {
        if (!OrderStore.Orders.Any(o => o.Id == orderId))
            return $"Error: order {orderId} not found. No ticket was created.";
        return JsonSerializer.Serialize(new { ticketId = $"RF-{orderId}-01", orderId, status = "WaitingForHuman", reason });
    }
}
