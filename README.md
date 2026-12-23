# AlgoSharp

**Algorithms, animated — with real C# code.**

Source code for the [AlgoSharp YouTube channel](https://www.youtube.com/@algosharp): short visual lessons on algorithms and data structures for .NET developers, plus coding-interview prep.

| # | Episode | Video | Code |
|---|---------|-------|------|
| 1 | Binary Search | [Watch](https://www.youtube.com/watch?v=zwUZVi6ZqI0) | [Ep01-BinarySearch](Ep01-BinarySearch) |
| 2 | Selection Sort & Arrays vs Linked Lists | [Watch](https://youtu.be/YqeHRoj_qh4) | [Ep02-SelectionSort](Ep02-SelectionSort) |
| 3 | Recursion & the Call Stack | [Watch](https://youtu.be/per5WHk_g7s) | [Ep03-Recursion](Ep03-Recursion) |
| 4 | Divide & Conquer and Quicksort | [Watch](https://youtu.be/sHcv-bNNQ6Q) | [Ep04-Quicksort](Ep04-Quicksort) |
| 5 | Hash Tables | [Watch](https://youtu.be/zdC7223jj5A) | [Ep05-HashTables](Ep05-HashTables) |
| 6 | Graphs & Breadth-First Search | [Watch](https://youtu.be/OlF1_N2YDuU) | [Ep06-Graphs](Ep06-Graphs) |
| 7 | Weighted Graphs & Dijkstra's Algorithm | Coming soon | [Ep07-Dijkstra](Ep07-Dijkstra) |
| 8 | Greedy Algorithms | Coming soon | [Ep08-Greedy](Ep08-Greedy) |

## AlgoSharp Agents: building AI agents in C#

A second series on the same channel: AI agents with `Microsoft.Extensions.AI`, step by step. Every demo also runs offline (scripted) or on a local model with [Ollama](https://ollama.com).

| # | Episode | Video | Code |
|---|---------|-------|------|
| 1 | An agent is just a loop | Coming soon | [Agents/Ep01-AgentLoop](Agents/Ep01-AgentLoop) |
| 2 | Tool calling: the model only asks | Coming soon | [Agents/Ep02-ToolCalling](Agents/Ep02-ToolCalling) |
| 3 | Permissions & human approval | Coming soon | [Agents/Ep03-Permissions](Agents/Ep03-Permissions) |
| 4 | MCP: tools from a separate server | Coming soon | [Agents/Ep04-MCP](Agents/Ep04-MCP) |
| 5 | RAG: grounding answers in documents | Coming soon | [Agents/Ep05-RAG](Agents/Ep05-RAG) |

```bash
dotnet run --project Agents/Ep01-AgentLoop                        # scripted demo, no model needed
dotnet run --project Agents/Ep01-AgentLoop -- --ollama llama3.2   # real local model
dotnet run --project Agents/Ep04-MCP/OrderDesk.Host                # MCP: host starts the server
dotnet run --project Agents/Ep05-RAG                              # RAG: BM25, access filter, citations
```

## Run the code

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/samanelf/AlgoSharp.git
cd AlgoSharp
dotnet run --project Ep01-BinarySearch
dotnet run --project Ep02-SelectionSort
dotnet run --project Ep03-Recursion
dotnet run --project Ep04-Quicksort
dotnet run --project Ep05-HashTables
dotnet run --project Ep06-Graphs
dotnet run --project Ep07-Dijkstra
dotnet run --project Ep08-Greedy
```

## What's inside

**Episode 1 — Binary Search**
- Iterative and recursive binary search
- The `(low + high) / 2` overflow bug and the safe fix
- `Array.BinarySearch` and the `~` insert-position trick
- Interview: first occurrence in an array with duplicates
- Interview: search in a rotated sorted array

**Episode 2 — Selection Sort**
- `List<T>` vs `LinkedList<T>`: insert, read, and how `List<T>` grows
- Selection sort with a tuple swap, plus a version that counts comparisons and swaps
- Why it's O(n²), and how `Array.Sort` (introsort) and LINQ `OrderBy` (stable) compare
- Interview: is selection sort stable?
- Bonus: the k smallest items in O(n · k)

**Episode 3 — Recursion**
- Base case and recursive case (`Countdown`, `Factorial`)
- Searching nested folders recursively, and with a loop + `Stack<T>`
- Why deep recursion causes a `StackOverflowException`
- The Fibonacci trap: exponential calls vs memoization (O(n))
- Interview: recursive palindrome check

**Episode 4 — Quicksort**
- Episode 3 challenge solution: recursive `Sum`
- Readable quicksort (LINQ) and in-place quicksort (Lomuto partition)
- Why the pivot matters: O(n log n) vs O(n²) on sorted input
- What `Array.Sort` really does: introsort
- Interview: k-th smallest with quickselect

**Episode 5 — Hash Tables**
- Episode 4 challenge solution: quicksort with a random pivot
- `Dictionary`, `TryGetValue` and `HashSet` in practice
- A tiny hash table with chaining, load factor and resizing (`SimpleHashMap`)
- The `GetHashCode` trap: classes vs records, and mutated keys
- Interview: Two Sum in O(n)

## Challenges

Every episode ends with a small challenge. Post your answer in the YouTube comments, or open a pull request in a `solutions/` folder.

## Community

- YouTube: [@algosharp](https://www.youtube.com/@algosharp)

MIT licensed.
