using AlgoSharp.Ep08;

// AlgoSharp — Episode 8: Greedy Algorithms
// Run:  dotnet run --project Ep08-Greedy

Console.WriteLine("=== Episode 7 challenge: Dijkstra with the route ===");
var roads = new Dictionary<string, List<(string To, int Cost)>>
{
    ["Home"]    = [("Bridge", 6), ("Mall", 2)],
    ["Mall"]    = [("Bridge", 3), ("Park", 8)],
    ["Bridge"]  = [("Station", 1)],
    ["Station"] = [("Park", 2), ("Office", 9)],
    ["Park"]    = [("Office", 3)],
};
var (cost, path) = Greedy.FastestRoute(roads, "Home", "Office");
Console.WriteLine($"{cost} min: {string.Join(" -> ", path)}");     // 11 min: Home -> Mall -> Bridge -> Station -> Park -> Office

Console.WriteLine();
Console.WriteLine("=== Meeting scheduling (minutes after 9:00) ===");
List<(string Name, int Start, int End)> meetings =
[
    ("A", 0, 90), ("B", 30, 60), ("C", 60, 120), ("D", 90, 180), ("E", 120, 150),
    ("F", 135, 240), ("G", 180, 210), ("H", 210, 300), ("I", 240, 270),
];
var picked = Greedy.PickMeetings(meetings);
Console.WriteLine($"{picked.Count} meetings: {string.Join(", ", picked.Select(m => m.Name))}");   // 5: B, C, E, G, I

Console.WriteLine();
Console.WriteLine("=== Greedy coins ===");
Console.WriteLine($"63 with 25/10/5/1: {string.Join(" + ", Greedy.GreedyCoins([25, 10, 5, 1], 63))}");  // 6 coins
Console.WriteLine($" 6 with 4/3/1:     {string.Join(" + ", Greedy.GreedyCoins([4, 3, 1], 6))}  (best is 3 + 3)");

Console.WriteLine();
Console.WriteLine("=== Set cover: fewest warehouses ===");
var areas = new HashSet<string> { "1", "2", "3", "4", "5", "6", "7", "8" };
var warehouses = new Dictionary<string, HashSet<string>>
{
    ["W1"] = ["1", "2", "3", "4"],
    ["W2"] = ["3", "4", "5"],
    ["W3"] = ["5", "6", "7"],
    ["W4"] = ["1", "5", "8"],
    ["W5"] = ["7", "8"],
};
Console.WriteLine(string.Join(" + ", Greedy.SetCover(areas, warehouses)));     // W1 + W3 + W4

Console.WriteLine();
Console.WriteLine("=== Interview: jump game ===");
Console.WriteLine($"[2,3,1,1,4] -> {Greedy.CanJump([2, 3, 1, 1, 4])}");      // True
Console.WriteLine($"[3,2,1,0,4] -> {Greedy.CanJump([3, 2, 1, 0, 4])}");      // False

// Your challenge: with coins 1, 5, 6, 9, find an amount where GreedyCoins
// uses more coins than necessary.
