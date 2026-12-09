# AlgoSharp Agents · Ep. 3: Permissions and human approval

```
dotnet run
```
No model needed. Each demo plays the calls a model might send and shows what `PermissionGate` does:

| Demo | What it shows |
|---|---|
| 1 | Identity comes from the session; another customer's order is denied (reads need checks too) |
| 2 | The agent can only draft a refund; a person approves; execution needs that approval |
| 3 | The order changed after approval: the old approval no longer counts |
| 4 | Two concurrent executions of one approval: exactly one refund (atomic check-and-claim) |
| 5 | An instruction hidden in an order note can't create an approval |
| 6 | A lost response: the operation is marked Uncertain, a retry is blocked, and it's reconciled by asking the bank |

This is a teaching model: in-memory, single process, fake bank. A production version needs real authentication, persistent operation records, and a payment provider that supports lookups or idempotency keys.

🧩 **Challenge:** write the permission-matrix row for a `send_email` tool: who can trigger it, to whom, with what content, and when a person must approve.
