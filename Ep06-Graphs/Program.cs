using AlgoSharp.Ep06;

// AlgoSharp — Episode 6: Graphs & Breadth-First Search
// Run:  dotnet run --project Ep06-Graphs

Console.WriteLine("=== Episode 5 challenge: first repeated character ===");
Console.WriteLine($"algosharp -> {Graphs.FirstRepeated("algosharp")}");      // a

Console.WriteLine();
Console.WriteLine("=== A graph as an adjacency list ===");
var graph = new Dictionary<string, List<string>>
{
    ["You"]  = ["Ali", "Sara", "Mina"],
    ["Ali"]  = ["Reza"],
    ["Sara"] = ["Neda", "Reza"],
    ["Mina"] = ["Omid"],
    ["Reza"] = ["Lina"],
    ["Omid"] = ["Lina"],
    ["Neda"] = [],
    ["Lina"] = [],
};
foreach (var (person, friends) in graph)
    Console.WriteLine($"{person,-5} -> {string.Join(", ", friends)}");

Console.WriteLine();
Console.WriteLine("=== BFS: closest mentor ===");
var mentors = new HashSet<string> { "Omid", "Lina" };
Console.WriteLine($"Closest mentor: {Graphs.FindClosest(graph, "You", mentors.Contains)}");  // Omid

Console.WriteLine();
Console.WriteLine("=== Shortest path with parents ===");
var path = Graphs.ShortestPath(graph, "You", "Omid");
Console.WriteLine(path is null ? "no path" : string.Join(" -> ", path));      // You -> Mina -> Omid

Console.WriteLine();
Console.WriteLine("=== Interview: shortest path in a grid ===");
string[] maze =
[
    "S..#.....",
    ".#.#.##..",
    ".#...#..#",
    ".####.#..",
    "......#.#",
    "#.##....E",
];
Console.WriteLine($"Steps to exit: {Graphs.GridShortestPath(maze)}");        // 13

// Your challenge: change FindClosest so it also returns how many steps away
// the mentor is. Hint: store each person's distance when you enqueue them.
