using AlgoSharp.Ep05;

// AlgoSharp — Episode 5: Hash Tables
// Run:  dotnet run --project Ep05-HashTables

Console.WriteLine("=== Episode 4 challenge: random pivot ===");
int[] sorted = Enumerable.Range(1, 20).ToArray();          // sorted input: the old worst case
HashTables.QuickSortRandom(sorted, 0, sorted.Length - 1);
Console.WriteLine(string.Join(", ", sorted));

Console.WriteLine();
Console.WriteLine("=== Dictionary: O(1) lookups ===");
var prices = new Dictionary<string, decimal>
{
    ["apple"] = 0.67m,
    ["milk"]  = 1.49m,
};
prices["bread"] = 2.10m;                                   // add or update
if (prices.TryGetValue("milk", out var p))                 // one lookup, no exception
    Console.WriteLine($"milk costs {p}");
Console.WriteLine($"Has 'kiwi'? {prices.ContainsKey("kiwi")}");

var tags = new HashSet<string> { "csharp", "dotnet" };
Console.WriteLine($"HashSet contains 'csharp'? {tags.Contains("csharp")}");

Console.WriteLine();
Console.WriteLine("=== A tiny hash table with chaining ===");
var map = new SimpleHashMap<string, decimal>();
foreach (var (name, price) in new[] { ("milk", 1.49m), ("rice", 3.20m), ("tea", 2.30m), ("apple", 0.67m),
                                      ("eggs", 2.75m), ("bread", 2.10m), ("honey", 5.60m), ("kiwi", 0.90m) })
{
    map.Set(name, price);
    Console.WriteLine($"Added {name,-6} count = {map.Count}, capacity = {map.Capacity,2}, load factor = {map.LoadFactor:0.00}");
}
Console.WriteLine($"TryGet(\"apple\") -> {(map.TryGet("apple", out var ap) ? ap.ToString() : "not found")}");

Console.WriteLine();
Console.WriteLine("=== The GetHashCode trap ===");
var visitedClass = new HashSet<PointClass> { new PointClass { X = 1, Y = 2 } };
Console.WriteLine($"class:  Contains(1, 2)? {visitedClass.Contains(new PointClass { X = 1, Y = 2 })}");   // False

var visitedRecord = new HashSet<Point> { new Point(1, 2) };
Console.WriteLine($"record: Contains(1, 2)? {visitedRecord.Contains(new Point(1, 2))}");                 // True

// Never mutate a key after adding it: its hash changes and it lands in the "wrong" slot.
var box = new MutableKey { Id = 1 };
var lost = new HashSet<MutableKey> { box };
box.Id = 2;
Console.WriteLine($"mutated key: Contains(same object)? {lost.Contains(box)}");                          // False (usually)

Console.WriteLine();
Console.WriteLine("=== Interview: Two Sum ===");
Console.WriteLine($"TwoSum([3, 8, 11, 4, 6], 10) -> {HashTables.TwoSum(new[] { 3, 8, 11, 4, 6 }, 10)}");  // (3, 4)

// 🧩 Your challenge: write FirstRepeated(string s) that returns the first character that repeats,
//    using a HashSet<char>. For "algosharp" the answer is 'a'. Post your solution in the comments!

class PointClass { public int X, Y; }          // reference equality by default

record struct Point(int X, int Y);             // value equality + GetHashCode for free

class MutableKey
{
    public int Id;
    public override bool Equals(object? obj) => obj is MutableKey m && m.Id == Id;
    public override int GetHashCode() => Id.GetHashCode();
}
