namespace AlgoSharp.Ep06;

/// <summary>
/// AlgoSharp — Episode 6: Graphs and Breadth-First Search.
/// </summary>
public static class Graphs
{
    /// <summary>
    /// Episode 5 challenge solution: the first character that appears twice.
    /// HashSet.Add returns false when the item is already in the set.
    /// </summary>
    public static char? FirstRepeated(string s)
    {
        var seen = new HashSet<char>();
        foreach (char c in s)
            if (!seen.Add(c)) return c;
        return null;
    }

    /// <summary>
    /// Breadth-first search: the closest node (other than start) that matches.
    /// O(V + E).
    /// </summary>
    public static string? FindClosest(Dictionary<string, List<string>> graph,
                                      string start, Func<string, bool> isMentor)
    {
        var queue = new Queue<string>();
        var visited = new HashSet<string> { start };
        queue.Enqueue(start);
        while (queue.Count > 0)
        {
            var person = queue.Dequeue();
            if (person != start && isMentor(person)) return person;
            foreach (var friend in graph[person])
                if (visited.Add(friend)) queue.Enqueue(friend);
        }
        return null;
    }

    /// <summary>
    /// BFS that remembers each node's parent, then walks back to build the path.
    /// Returns null when the target can't be reached.
    /// </summary>
    public static List<string>? ShortestPath(Dictionary<string, List<string>> graph,
                                             string start, string target)
    {
        var parent = new Dictionary<string, string?> { [start] = null };
        var queue = new Queue<string>();
        queue.Enqueue(start);
        while (queue.Count > 0)
        {
            var node = queue.Dequeue();
            if (node == target)
            {
                var path = new List<string>();
                for (string? n = node; n != null; n = parent[n]) path.Add(n);
                path.Reverse();
                return path;
            }
            foreach (var next in graph[node])
                if (parent.TryAdd(next, node)) queue.Enqueue(next);
        }
        return null;
    }

    /// <summary>
    /// Interview classic: fewest steps from 'S' to 'E' in a grid ('#' = wall).
    /// Moves: up, down, left, right. Returns -1 if the exit can't be reached.
    /// </summary>
    public static int GridShortestPath(string[] grid)
    {
        int rows = grid.Length, cols = grid[0].Length;
        var dist = new int[rows, cols];
        var queue = new Queue<(int R, int C)>();
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < cols; c++)
            {
                dist[r, c] = -1;
                if (grid[r][c] == 'S') { dist[r, c] = 0; queue.Enqueue((r, c)); }
            }

        (int dr, int dc)[] moves = [(-1, 0), (1, 0), (0, -1), (0, 1)];
        while (queue.Count > 0)
        {
            var (r, c) = queue.Dequeue();
            if (grid[r][c] == 'E') return dist[r, c];
            foreach (var (dr, dc) in moves)
            {
                int nr = r + dr, nc = c + dc;
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
                if (grid[nr][nc] == '#' || dist[nr, nc] != -1) continue;
                dist[nr, nc] = dist[r, c] + 1;
                queue.Enqueue((nr, nc));
            }
        }
        return -1;
    }
}
