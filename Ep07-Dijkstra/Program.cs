using AlgoSharp.Ep07;

// AlgoSharp — Episode 7: Dijkstra's Algorithm
// Run:  dotnet run --project Ep07-Dijkstra

Console.WriteLine("=== Episode 6 challenge: steps to the closest mentor ===");
var people = new Dictionary<string, List<string>>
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
var mentors = new HashSet<string> { "Omid", "Lina" };
Console.WriteLine($"Steps: {ShortestPaths.ClosestMentorSteps(people, "You", mentors.Contains)}");   // 2

Console.WriteLine();
Console.WriteLine("=== Dijkstra: fastest minutes from Home ===");
var roads = new Dictionary<string, List<(string To, int Cost)>>
{
    ["Home"]    = [("Bridge", 6), ("Mall", 2)],
    ["Mall"]    = [("Bridge", 3), ("Park", 8)],
    ["Bridge"]  = [("Station", 1)],
    ["Station"] = [("Park", 2), ("Office", 9)],
    ["Park"]    = [("Office", 3)],
    ["Office"]  = [],
};
foreach (var (place, minutes) in ShortestPaths.Dijkstra(roads, "Home").OrderBy(kv => kv.Value))
    Console.WriteLine($"{place,-8} {minutes,3} min");                                // Office 11

Console.WriteLine();
Console.WriteLine("=== Interview: network delay time ===");
var network = new Dictionary<string, List<(string To, int Cost)>>
{
    ["S1"] = [("S2", 2), ("S3", 5)],
    ["S2"] = [("S3", 1), ("S4", 6)],
    ["S3"] = [("S4", 2)],
    ["S4"] = [("S5", 1)],
};
Console.WriteLine($"Delay: {ShortestPaths.NetworkDelay(network, "S1", 5)} ms");     // 6

// Your challenge: make Dijkstra return the fastest route itself, not just costs.
// Hint: save where each node came from whenever you update its cost.
