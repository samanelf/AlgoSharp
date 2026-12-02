using AlgoSharp.Ep01;

// AlgoSharp — Episode 1: Binary Search
// Run:  dotnet run --project Ep01-BinarySearch

int[] items = { 2, 5, 8, 12, 16, 23, 38, 41, 45, 56, 62, 71, 77, 84, 90, 97 };

Console.WriteLine("=== Binary search ===");
Console.WriteLine($"Search(77)            -> {BinarySearch.Search(items, 77)}");                  // 12
Console.WriteLine($"Search(50)            -> {BinarySearch.Search(items, 50)}");                  // -1
Console.WriteLine($"SearchRecursive(77)   -> {BinarySearch.SearchRecursive(items, 77, 0, items.Length - 1)}"); // 12

Console.WriteLine();
Console.WriteLine("=== Simple search vs binary search: steps for 1,000,000 items ===");
int n = 1_000_000;
Console.WriteLine($"Simple search (worst case): {n:N0} steps");
Console.WriteLine($"Binary search (worst case): {(int)Math.Ceiling(Math.Log2(n))} steps");     // 20

Console.WriteLine();
Console.WriteLine("=== The overflow bug ===");
int low = 1_500_000_000, high = 2_000_000_000;
int badMid = unchecked((low + high) / 2);     // C# wraps around by default (unchecked)
int goodMid = low + (high - low) / 2;
Console.WriteLine($"(low + high) / 2        = {badMid:N0}");   // -397,483,648  -> IndexOutOfRangeException
Console.WriteLine($"low + (high - low) / 2  = {goodMid:N0}");  // 1,750,000,000

Console.WriteLine();
Console.WriteLine("=== Built into .NET ===");
int i = Array.BinarySearch(items, 77);
int j = Array.BinarySearch(items, 50);
Console.WriteLine($"Array.BinarySearch(77) -> {i}");      // 12
Console.WriteLine($"Array.BinarySearch(50) -> {j}");      // -10 (not found)
Console.WriteLine($"~{j} = {~j}  (where 50 should be inserted)");  // 9

var list = new List<int>(items);
Console.WriteLine($"List<int>.BinarySearch(77) -> {list.BinarySearch(77)}"); // 12

Console.WriteLine();
Console.WriteLine("=== Interview: first occurrence ===");
int[] dup = { 2, 4, 7, 7, 7, 7, 7, 9, 12, 15, 18 };
Console.WriteLine($"FindFirst(7) -> {BinarySearch.FindFirst(dup, 7)}");     // 2

Console.WriteLine();
Console.WriteLine("=== Interview: rotated array ===");
int[] rotated = { 40, 45, 56, 62, 71, 77, 84, 2, 5, 8, 12, 16, 23 };
Console.WriteLine($"SearchRotated(5)  -> {BinarySearch.SearchRotated(rotated, 5)}");   // 8
Console.WriteLine($"SearchRotated(62) -> {BinarySearch.SearchRotated(rotated, 62)}");  // 3
Console.WriteLine($"SearchRotated(99) -> {BinarySearch.SearchRotated(rotated, 99)}");  // -1

// 🧩 Your challenge: write FindLast(int[] items, int target) that returns the index
//    of the LAST 7 in `dup` (the answer is 6). Post your solution in the YouTube comments!
