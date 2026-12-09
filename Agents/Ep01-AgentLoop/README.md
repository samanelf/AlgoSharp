# AlgoSharp Agents · Ep. 1: An agent is just a loop

The agent loop, written by hand with `Microsoft.Extensions.AI`.

```
dotnet run                        # scripted demo, no model needed
dotnet run -- --ollama llama3.2   # real local model (install Ollama, then: ollama pull llama3.2)
```

| File | What it shows |
|---|---|
| `AgentLoop.cs` | The loop: ask the model, run the tools it asks for, stop on an answer or at the step limit |
| `OrderDeskTools.cs` | Two read-only tools for the OrderDesk example |
| `ScriptedChatClient.cs` | A fake `IChatClient` that replays fixed replies, so the demo runs offline |
| `Program.cs` | Demo 1 (normal run) and Demo 2 (a model that never stops) |

The scripted client only demonstrates the loop's mechanics. It is not evidence of how a real model behaves.

🧩 **Challenge:** write the agent contract for an agent of your own: goal, tools, autonomy rung, stop conditions, and what needs a human.
