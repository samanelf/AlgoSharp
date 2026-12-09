using System.ComponentModel;

namespace AlgoSharp.Agents.Ep01;

// OrderDesk: the support assistant we build across the whole series.
// In Episode 1 it has only two READ-ONLY tools. Refunds are not a tool yet:
// per the agent contract, a refund always goes to a human.
public static class OrderDeskTools
{
    public record Order(int Id, string Item, decimal Price, string Status, DateOnly DeliveredOn);

    private static readonly Dictionary<int, Order> Orders = new()
    {
        [1042] = new(1042, "Ceramic mug set", 34.90m, "Delivered", new DateOnly(2026, 12, 1)),
        [1043] = new(1043, "Desk lamp", 49.00m, "Shipped", default),
    };

    [Description("Looks up an order by its number. Returns item, price, status and delivery date.")]
    public static string GetOrder([Description("The order number, e.g. 1042")] int orderId) =>
        Orders.TryGetValue(orderId, out var o)
            ? $"Order {o.Id}: {o.Item}, ${o.Price}, status {o.Status}" +
              (o.Status == "Delivered" ? $", delivered {o.DeliveredOn:yyyy-MM-dd}" : "")
            : $"No order {orderId} found.";

    [Description("Returns the shop's refund policy.")]
    public static string GetRefundPolicy() =>
        "Damaged items: full refund within 30 days of delivery. " +
        "Refunds are issued by a human support agent after review.";
}
