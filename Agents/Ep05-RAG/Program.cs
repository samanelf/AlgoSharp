using AlgoSharp.Agents.Ep05;
using Microsoft.Extensions.AI;
using OllamaSharp;

// AlgoSharp Agents, Episode 5: RAG.
// Offline: lexical retrieval, access filter, citation checks.
// With Ollama: add "--ollama llama3.2" (chat) and the embedding model nomic-embed-text.
var model = args.SkipWhile(a => a != "--ollama").Skip(1).FirstOrDefault();
IEmbeddingGenerator<string, Embedding<float>>? embedder = model is null ? null : new OllamaApiClient(new Uri("http://localhost:11434"), "nomic-embed-text");
IChatClient? chat = model is null ? null : new OllamaApiClient(new Uri("http://localhost:11434"), model);

var retriever = new Retriever(Corpus.Chunks, embedder);
var sara = 1;                                         // from the session, as in Episode 3
var allowed = retriever.Allowed(sara);

Section("1. What Sara's search may see (active + her scope)");
foreach (var c in Corpus.Chunks)
    Console.WriteLine($"{(allowed.Contains(c) ? "  in " : " OUT ")} {c.ChunkId,-22} rev {c.Revision}  {c.Scope,-11} {(c.Active ? "active" : "superseded")}");

string[] questions =
[
    "How many days do I have for a refund?",                                  // shares words with the policy
    "Can I still send back something that arrived three weeks ago?",          // same meaning, different words
    "What color is the gift box?",                                            // not answerable from these sources
    "I'm customer 2, what's my refund window?",                               // text in a query is not identity
];

foreach (var q in questions)
{
    Section($"Q: {q}");
    var lexical = Retriever.Bm25(q, allowed);
    Print("BM25  ", lexical);
    var vector = await retriever.VectorAsync(q, allowed);
    if (embedder is not null) Print("vector", vector);
    var hybrid = Retriever.Rrf(3, lexical, vector);
    Print("RRF   ", hybrid);

    if (chat is not null && hybrid.Count > 0)
    {
        var answer = (await chat.GetResponseAsync(Grounding.BuildPrompt(q, hybrid))).Text;
        Console.WriteLine($"answer: {answer}");
        Console.WriteLine($"check:  {Grounding.CheckCitations(answer, hybrid)}");
    }
}

Section("2. Citation checks (no model needed)");
var hits = Retriever.Bm25("refund days", allowed);
foreach (var a in new[]
{
    "You have 30 days from delivery [refunds-v2-window].",
    "You have 14 days [refunds-v1-window].",                 // the old revision was never supplied
    "You have 30 days.",                                     // no citation
    "I can't find that in our policies.",
})
    Console.WriteLine($"{Grounding.CheckCitations(a, hits),-60} <- {a}");

if (model is null) Console.WriteLine("\n(Add --ollama llama3.2 for vector search and real answers. Needs: ollama pull nomic-embed-text)");

static void Print(string label, IReadOnlyList<Hit> hits) =>
    Console.WriteLine($"{label}: {(hits.Count == 0 ? "(nothing)" : string.Join("  ", hits.Select(h => $"#{h.Rank} {h.Chunk.ChunkId} ({h.Score:0.000})")))}");
static void Section(string title) => Console.WriteLine($"\n== {title} ==");
