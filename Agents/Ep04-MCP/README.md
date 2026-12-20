# Episode 4: MCP, tools from a separate server

OrderDesk's read-only tools move out of the app and into an **MCP server**. Any MCP host can now use them.

| Project | Role |
|---|---|
| `OrderDesk.McpServer` | MCP **server** over stdio: tools `search_orders`, `get_order`, a resource (`orderdesk://policies/refunds`) and a prompt (`summarize_orders`) |
| `OrderDesk.Host` | The **host**. It starts the server as a child process and talks to it with an MCP **client** |

```bash
dotnet run --project Agents/Ep04-MCP/OrderDesk.Host                       # discovery + calls, no model needed
dotnet run --project Agents/Ep04-MCP/OrderDesk.Host -- --ollama llama3.2  # a local model uses the MCP tools
```

## What the demo shows

1. **Connected**: server name, version and the negotiated protocol version.
2. **Discovery**: `tools/list`, `resources/list`, `prompts/list`.
3. **Calls**: an allowed call, another customer's order (the same "not found" as a missing one), and bad input (`isError`, so the model can correct it).
4. **A resource**: context the host reads, not an action the model requests.
5. **The host decides** which tools the model sees (an allowlist). `ReadOnly = true` is only a hint to the client.

## Rules this code follows

- **stdout is the message channel.** The server never writes to the console; logs go to stderr.
- **Identity comes from the host**, through an environment variable it sets when it starts the server. It is never a tool argument.
- **MCP standardizes the connection, not the access decision.** The scope checks from Episode 3 still run inside the server.

Packages: `ModelContextProtocol` 2.5.0 (MCP spec 2026-07-28), `Microsoft.Extensions.AI` 11.1.0, `OllamaSharp` 5.5.6.

## Challenge

Add a `draft_refund` tool to the server. Which annotations would you set? And what must the host still check, even if the tool says `Destructive = false`?
