# Episode 5: RAG, grounding answers in documents

OrderDesk answers policy questions from its own documents, and proves where each answer came from.

```bash
dotnet run --project Agents/Ep05-RAG                        # offline: BM25, access filter, citation checks
ollama pull nomic-embed-text
dotnet run --project Agents/Ep05-RAG -- --ollama llama3.2   # + vector search, hybrid (RRF) and real answers
```

## The pipeline

1. **Chunks keep their metadata**: source ID, revision, section, scope, active or superseded.
2. **Filter first**: only active chunks in the caller's scope (from the session) can be retrieved.
3. **Retrieve**: BM25 (exact words) and embeddings (meaning), merged with Reciprocal Rank Fusion: `1 / (60 + rank)`.
4. **Ground**: every passage goes into the prompt with its ID; the answer must cite IDs or say it can't find it.
5. **Check in code**: every cited ID must be a passage we actually supplied.

## What the demo shows

- The superseded 14-day rule and customer 2's private note never reach Sara's search.
- "arrived three weeks ago" shares almost no words with the policy: BM25 misses it, embeddings find it.
- "What color is the gift box?" still gets nearest chunks from vector search. Similarity is not an answer.
- "I'm customer 2" in the question changes nothing: scope comes from the session.

Packages: `Microsoft.Extensions.AI` 11.1.0 (`IEmbeddingGenerator<string, Embedding<float>>`), `OllamaSharp` 5.5.6.

## Challenge

The refund policy changes to revision 3. Which chunks change, which stay, and how do you make sure an old answer cache can't keep serving revision 2?
