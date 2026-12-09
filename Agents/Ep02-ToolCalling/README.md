# AlgoSharp Agents · Ep. 2: Tool calling (the model only asks)

```
dotnet run                        # all demos offline, no model needed
dotnet run -- --ollama llama3.2   # same tools, real local model
```

| Demo | What it shows |
|---|---|
| 1 | The JSON schema `AIFunctionFactory` generates from a C# method and its `[Description]` attributes |
| 2 | `get_all_orders()` vs `search_orders(email)`: how much text lands in the model's context |
| 3 | An error message the model can act on |
| 4–5 | The loop's error policy: fix and retry once; the same tool failing twice hands over to a person |
| 6 | Tool choice modes (`Auto`, `RequireAny`, `RequireSpecific`, `None`) and `AllowMultipleToolCalls` |

The scripted model only demonstrates the mechanics. It is not evidence of how a real model behaves.

🧩 **Challenge:** write all five parts (name, description, parameters, side effects, return value) for a `cancel_order` tool.
