namespace AlgoSharp.Ep08;

/// <summary>
/// AlgoSharp — Episode 8: Greedy Algorithms.
/// </summary>
public static class Greedy
{
    /// <summary>
    /// Episode 7 challenge solution: Dijkstra that also returns the fastest route.
    /// Returns (cost, path) or (-1, empty) if the target can't be reached.
    /// </summary>
    public static (int Cost, List<string> Path) FastestRoute(
        Dictionary<string, List<(string To, int Cost)>> graph, string start, string target)
    {
        var dist = new Dictionary<string, int> { [start] = 0 };
        var prev = new Dictionary<string, string>();
        var pq = new PriorityQueue<string, int>();
        pq.Enqueue(start, 0);
        while (pq.TryDequeue(out var node, out var d))
        {
            if (d > dist[node]) continue;
            if (!graph.TryGetValue(node, out var edges)) continue;
            foreach (var (to, cost) in edges)
            {
                int nd = d + cost;
                if (nd < dist.GetValueOrDefault(to, int.MaxValue))
                {
                    dist[to] = nd;
                    prev[to] = node;            // where we came from
                    pq.Enqueue(to, nd);
                }
            }
        }
        if (!dist.ContainsKey(target)) return (-1, []);

        var path = new List<string> { target };
        while (prev.TryGetValue(path[^1], out var p)) path.Add(p);
        path.Reverse();
        return (dist[target], path);
    }

    /// <summary>
    /// Interval scheduling: as many non-overlapping meetings as possible.
    /// Greedy rule: always take the meeting that ends first. O(n log n).
    /// </summary>
    public static List<(string Name, int Start, int End)> PickMeetings(
        List<(string Name, int Start, int End)> meetings)
    {
        var picked = new List<(string Name, int Start, int End)>();
        int freeAt = int.MinValue;
        foreach (var m in meetings.OrderBy(m => m.End))
        {
            if (m.Start >= freeAt)
            {
                picked.Add(m);
                freeAt = m.End;
            }
        }
        return picked;
    }

    /// <summary>
    /// Greedy coin change: biggest coin first. Fast, but NOT always optimal
    /// (coins 1, 3, 4 and amount 6 give 4+1+1 instead of 3+3).
    /// </summary>
    public static List<int> GreedyCoins(int[] coins, int amount)
    {
        var used = new List<int>();
        foreach (int c in coins.OrderDescending())
            while (amount >= c) { used.Add(c); amount -= c; }
        return used;
    }

    /// <summary>
    /// Greedy set cover: keep picking the set that covers the most uncovered items.
    /// Not always optimal, but fast and close (the exact problem is NP-hard).
    /// </summary>
    public static List<string> SetCover(HashSet<string> needed, Dictionary<string, HashSet<string>> sets)
    {
        var left = new HashSet<string>(needed);
        var chosen = new List<string>();
        while (left.Count > 0)
        {
            string? best = null; int bestCount = 0;
            foreach (var (name, items) in sets)
            {
                int count = items.Count(left.Contains);
                if (count > bestCount) { best = name; bestCount = count; }
            }
            if (best is null) break;                  // the rest can't be covered
            chosen.Add(best);
            left.ExceptWith(sets[best]);
        }
        return chosen;
    }

    /// <summary>
    /// Interview: jump game. Can you reach the last index? O(n) time, O(1) memory.
    /// </summary>
    public static bool CanJump(int[] nums)
    {
        int farthest = 0;
        for (int i = 0; i < nums.Length; i++)
        {
            if (i > farthest) return false;           // can't even get here
            farthest = Math.Max(farthest, i + nums[i]);
        }
        return true;
    }
}
