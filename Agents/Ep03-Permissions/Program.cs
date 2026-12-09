using AlgoSharp.Agents.Ep03;

// AlgoSharp Agents, Episode 3: Permissions and human approval.
// No model needed: every demo plays the calls a model might send, and shows what the gate does.

var sara = new Session(CustomerId: 1, Name: "Sara");
var bank = new PaymentGateway();
var gate = new PermissionGate(sara, bank);

Section("1. Right tool, valid JSON, wrong customer");
Console.WriteLine(gate.GetOrder(1042));   // Sara's order
Console.WriteLine(gate.GetOrder(1043));   // someone else's: denied, and nothing revealed

Section("2. The agent can draft. Only a person approves.");
var draft = gate.DraftRefund(1042); Console.WriteLine(draft);
Console.WriteLine(await gate.ExecuteAsync("op-001"));       // not approved yet
Console.WriteLine(gate.Approve("op-001", "support:Omid"));

Section("3. The record changed after approval");
Shop.Orders[1042] = Shop.Orders[1042] with { Price = 44.90m, Version = 2 };
Console.WriteLine(await gate.ExecuteAsync("op-001"));
Shop.Orders[1042] = Shop.Orders[1042] with { Price = 34.90m, Version = 3 };

Section("4. Two calls, one approval: exactly one refund");
gate.DraftRefund(1042); gate.Approve("op-002", "support:Omid");
var results = await Task.WhenAll(gate.ExecuteAsync("op-002"), gate.ExecuteAsync("op-002"));
foreach (var r in results) Console.WriteLine(r);
Console.WriteLine($"refunds sent to the bank: {bank.RefundsSent}");

Section("5. An instruction hidden in data");
Console.WriteLine(gate.GetOrder(1050));
Console.WriteLine("model (fooled by the note) calls: execute_refund(\"op-777\")");
Console.WriteLine(await gate.ExecuteAsync("op-777"));          // no such approved operation exists

Section("6. The response got lost");
gate.DraftRefund(1050); gate.Approve("op-003", "support:Omid");
bank.LoseNextResponse = true;
Console.WriteLine(await gate.ExecuteAsync("op-003"));
Console.WriteLine(await gate.ExecuteAsync("op-003"));          // a blind retry is blocked
Console.WriteLine(await gate.ReconcileAsync("op-003"));        // ask the bank instead
Console.WriteLine($"refunds sent to the bank: {bank.RefundsSent} (no duplicate)");

static void Section(string title) => Console.WriteLine($"\n== {title} ==");
