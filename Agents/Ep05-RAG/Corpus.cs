namespace AlgoSharp.Agents.Ep05;

// Every chunk keeps where it came from, which revision, who may read it, and whether it is still in force.
public sealed record Chunk(string ChunkId, string SourceId, int Revision, string Section, string Scope, bool Active, string Text);

public static class Corpus
{
    public static readonly Chunk[] Chunks =
    [
        new("refunds-v1-window", "refund-policy", 1, "Refund window", "public", Active: false,
            "Refunds: you can return an item within 14 days. An email receipt is enough."),
        new("refunds-v2-window", "refund-policy", 2, "Refund window", "public", Active: true,
            "Refunds: delivered orders can be returned within 30 days of delivery. The agent drafts the refund and a support person approves it."),
        new("refunds-v2-exceptions", "refund-policy", 2, "Exceptions", "public", Active: true,
            "Exception: gift cards and opened earbuds cannot be refunded, even inside the 30 day window."),
        new("shipping-v1-times", "shipping-policy", 1, "Delivery times", "public", Active: true,
            "Standard shipping takes 3 to 5 business days. Express shipping takes 1 to 2 business days."),
        new("note-customer-2", "support-notes", 1, "Account note", "customer:2", Active: true,
            "Customer 2 was promised a 60 day refund window as a one-time goodwill exception."),
    ];
}
