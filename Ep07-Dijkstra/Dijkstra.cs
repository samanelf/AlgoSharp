namespace AlgoSharp.Ep07;

/// <summary>
/// AlgoSharp — Episode 7: Weighted Graphs and Dijkstra's Algorithm.
/// </summary>
public static class ShortestPaths
{
    /// <summary>
    /// Episode 6 challenge solution: how many steps away is the closest mentor?
    /// BFS with a distance dictionary instead of a visited set. Returns -1 if none.
    /// </summary>
    public static int ClosestMentorSteps(Dictionary<string, List<string>> graph,
                                         string start, Func<string, bool> isMentor)
    {
        var dist = new Dictionary<string, int> { [start] = 0 };
        var queue = new Queue<string>();
        queue.Enqueue(start);
        while (queue.Count > 0)
        {
            var person = queue.Dequeue();
            if (person != start && isMentor(person)) return dist[person];
            foreach (var friend in graph[person])
                if (dist.TryAdd(friend, dist[person] + 1)) queue.Enqueue(friend);
        }
        return -1;
    }

    /// <summary>
    /// Dijkstra: cheapest cost from start to every reachable node.
    /// Weights must not be negative. O((V + E) log V).
    /// </summary>
    public static Dictionary<string, int> Dijkstra(
        Dictionary<string, List<(string To, int Cost)>> graph, string start)
    {
        var dist = new Dictionary<string, int> { [start] = 0 };
        var pq = new PriorityQueue<string, int>();
        pq.Enqueue(start, 0);
        while (pq.TryDequeue(out var node, out var d))
        {
            if (d > dist[node]) continue;      // old entry, skip
            if (!graph.TryGetValue(node, out var edges)) continue;
            foreach (var (to, cost) in edges)
            {
                int nd = d + cost;
                if (nd < dist.GetValueOrDefault(to, int.MaxValue))
                {
                    dist[to] = nd;
                    pq.Enqueue(to, nd);
                }
            }
        }
        return dist;
    }

    /// <summary>
    /// Interview classic: network delay time. A signal starts at <paramref name="start"/>;
    /// returns the time until all <paramref name="nodeCount"/> nodes have it, or -1.
    /// </summary>
    public static int NetworkDelay(Dictionary<string, List<(string To, int Cost)>> graph,
                                   string start, int nodeCount)
    {
        var dist = Dijkstra(graph, start);
        return dist.Count == nodeCount ? dist.Values.Max() : -1;
    }
}
