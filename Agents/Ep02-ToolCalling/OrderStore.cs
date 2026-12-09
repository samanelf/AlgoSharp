namespace AlgoSharp.Agents.Ep02;

public enum OrderStatus { Pending, Shipped, Delivered, Cancelled }

public record Customer(int Id, string Name, string Email);
public record Order(int Id, int CustomerId, string Item, decimal Price, OrderStatus Status, DateOnly PlacedOn);

// A small fake shop: 2,000 orders, and two different customers who share a name.
public static class OrderStore
{
    public static readonly List<Customer> Customers =
    [
        new(1, "Sara Ahmadi", "sara.a@example.com"),
        new(2, "Sara Ahmadi", "sara.ahmadi@example.com"),   // same name, different person
        new(3, "Omid Karimi", "omid@example.com"),
    ];

    public static readonly List<Order> Orders = Build();

    private static List<Order> Build()
    {
        var rnd = new Random(42);
        string[] items = ["Ceramic mug set", "Desk lamp", "USB-C cable", "Notebook", "Headphones", "Backpack"];
        var list = new List<Order>
        {
            new(1042, 1, "Ceramic mug set", 34.90m, OrderStatus.Delivered, new DateOnly(2026, 11, 28)),
            new(1043, 2, "Desk lamp", 49.00m, OrderStatus.Shipped, new DateOnly(2026, 12, 3)),
        };
        for (int id = 2000; list.Count < 2000; id++)
            list.Add(new(id, rnd.Next(3, 400), items[rnd.Next(items.Length)], rnd.Next(5, 200),
                (OrderStatus)rnd.Next(4), new DateOnly(2026, 1, 1).AddDays(rnd.Next(340))));
        return list;
    }
}
