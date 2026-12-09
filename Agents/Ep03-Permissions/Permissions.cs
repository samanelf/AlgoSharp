using System.Collections.Concurrent;

namespace AlgoSharp.Agents.Ep03;

// The permission gate: the model's call is a request; this class decides.
public sealed class PermissionGate(Session session, PaymentGateway payments, TimeProvider? clock = null)
{
    private readonly TimeProvider _clock = clock ?? TimeProvider.System;
    private readonly ConcurrentDictionary<string, Operation> _ops = new();   // the operation ledger, keyed by ID
    private int _next;

    // ---- read: still needs a scope check (reads can leak data) ----
    public string GetOrder(int orderId)
    {
        if (!Shop.Orders.TryGetValue(orderId, out var o) || !CanSee(o))
            return $"Error: order {orderId} not found for this customer.";      // deny by default, reveal nothing
        return $"Order {o.Id}: {o.Item}, ${o.Price}, {o.Status}. Note (customer-written, untrusted): \"{o.Note}\"";
    }

    // ---- side effect, step 1: the agent may only DRAFT a refund ----
    public string DraftRefund(int orderId)
    {
        if (!Shop.Orders.TryGetValue(orderId, out var o) || !CanSee(o))
            return $"Error: order {orderId} not found for this customer.";
        if (o.Status != "Delivered")
            return $"Error: order {orderId} is {o.Status}; only delivered orders can be refunded.";

        var op = new Operation($"op-{Interlocked.Increment(ref _next):D3}", "refund", o.Id, o.Price, o.Version,
            session.CustomerId, _clock.GetUtcNow().AddMinutes(30));
        _ops[op.Id] = op;
        return $"Draft {op.Id}: refund ${op.Amount} for order {o.Id} (v{o.Version}). Waiting for a person to approve. Nothing has been refunded.";
    }

    // ---- a PERSON approves (this is never a tool the model can call) ----
    public string Approve(string opId, string approver)
    {
        if (!_ops.TryGetValue(opId, out var op) || op.State != OpState.AwaitingApproval) return $"{opId}: nothing to approve.";
        op.State = OpState.Approved; op.ApprovedBy = approver;
        return $"{opId}: approved by {approver}.";
    }

    // ---- side effect, step 2: execute, with a final check, exactly one claim ----
    public async Task<string> ExecuteAsync(string opId)
    {
        if (!_ops.TryGetValue(opId, out var op)) return $"Error: no operation {opId}. Text in a conversation is not an approval.";

        lock (op)   // check-and-claim is ONE atomic step: two callers can't both pass
        {
            if (op.State is OpState.Completed) return $"{opId}: already done ({op.Result}). Not refunding twice.";
            if (op.State is OpState.Executing or OpState.Uncertain) return $"{opId}: in progress or uncertain. Not starting again.";
            if (op.State != OpState.Approved) return $"Error: {opId} is {op.State}, not approved.";
            if (_clock.GetUtcNow() > op.ExpiresAt) { op.State = OpState.Expired; return $"Error: approval for {opId} expired. Draft it again."; }
            var order = Shop.Orders[op.OrderId];
            if (order.Version != op.RecordVersionSeen || order.Price != op.Amount)
            { op.State = OpState.Rejected; return $"Error: order {order.Id} changed since it was approved (v{op.RecordVersionSeen} → v{order.Version}). Draft and approve again."; }
            if (!CanSee(order)) { op.State = OpState.Rejected; return "Error: no longer authorized."; }
            op.State = OpState.Executing;
        }

        try
        {
            op.Result = await payments.RefundAsync(op.Id, op.Amount);
            op.State = OpState.Completed;
            return $"{opId}: refunded ${op.Amount}. ({op.Result})";
        }
        catch (TimeoutException)
        {
            op.State = OpState.Uncertain;    // maybe it happened, maybe not. Don't guess, don't resend.
            return $"{opId}: no response from the payment service. Marked UNCERTAIN; a person must reconcile.";
        }
    }

    // Reconcile an uncertain operation by asking the remote side, never by sending again.
    public async Task<string> ReconcileAsync(string opId)
    {
        var op = _ops[opId];
        if (op.State != OpState.Uncertain) return $"{opId}: {op.State}";
        var found = await payments.LookupAsync(opId);
        op.State = found is null ? OpState.Approved : OpState.Completed;   // not sent -> may execute again; sent -> done
        op.Result = found;
        return found is null ? $"{opId}: never reached the bank. Safe to execute again." : $"{opId}: it DID go through ({found}). Marked completed.";
    }

    public Operation Op(string id) => _ops[id];
    private bool CanSee(Order o) => session.IsSupportAgent || o.CustomerId == session.CustomerId;
}

// A fake payment service that can "lose" a response after doing the work.
public sealed class PaymentGateway
{
    private readonly ConcurrentDictionary<string, string> _done = new();
    public bool LoseNextResponse { get; set; }
    private int _calls;
    public int RefundsSent => _calls;          // every refund request that reached the bank

    public async Task<string> RefundAsync(string opId, decimal amount)
    {
        await Task.Delay(50);
        Interlocked.Increment(ref _calls);
        _done.TryAdd(opId, $"bank-ref {opId.ToUpperInvariant()}");     // the money moved
        if (LoseNextResponse) { LoseNextResponse = false; throw new TimeoutException(); }   // ...but we never hear back
        return _done[opId];
    }

    public Task<string?> LookupAsync(string opId) => Task.FromResult(_done.TryGetValue(opId, out var r) ? r : null);
}
