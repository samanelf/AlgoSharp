using AlgoSharp.Ep04;

// AlgoSharp — Episode 4: Divide & Conquer and Quicksort
// Run:  dotnet run --project Ep04-Quicksort

Console.WriteLine("=== Episode 3 challenge: recursive Sum ===");
int[] nums = { 2, 4, 6 };
Console.WriteLine($"Sum([2, 4, 6])     = {Quicksort.Sum(nums)}");       // 12
Console.WriteLine($"SumFrom([2, 4, 6]) = {Quicksort.SumFrom(nums)}");   // 12

Console.WriteLine();
Console.WriteLine("=== Quicksort ===");
int[] data = { 33, 15, 10, 62, 47, 5, 28, 41 };
var simple = Quicksort.QuickSortSimple(data.ToList());
Console.WriteLine($"Readable version: {string.Join(", ", simple)}");

int[] inPlace = (int[])data.Clone();
Quicksort.QuickSort(inPlace);
Console.WriteLine($"In-place version: {string.Join(", ", inPlace)}");   // 5, 10, 15, 28, 33, 41, 47, 62

Console.WriteLine();
Console.WriteLine("=== Why the pivot matters (comparisons, n = 2,000) ===");
const int n = 2_000;
var rng = new Random(42);
int[] shuffled = Enumerable.Range(1, n).OrderBy(_ => rng.Next()).ToArray();
int[] sorted = Enumerable.Range(1, n).ToArray();
Console.WriteLine($"Shuffled input: {Quicksort.CountComparisons(shuffled),10:N0}   (≈ n log n)");
Console.WriteLine($"Sorted input:   {Quicksort.CountComparisons(sorted),10:N0}   (= n(n-1)/2 = {n * (n - 1) / 2:N0}, the worst case)");

Console.WriteLine();
Console.WriteLine("=== What .NET uses: introsort (always O(n log n)) ===");
int[] big = Enumerable.Range(1, 1_000_000).ToArray();     // already sorted: no problem for Array.Sort
var sw = System.Diagnostics.Stopwatch.StartNew();
Array.Sort(big);
Console.WriteLine($"Array.Sort on 1,000,000 sorted items: {sw.ElapsedMilliseconds} ms");

Console.WriteLine();
Console.WriteLine("=== Interview: k-th smallest (quickselect) ===");
int[] pick = (int[])data.Clone();
Console.WriteLine($"3rd smallest (k = 2): {Quicksort.QuickSelect(pick, 2)}");   // 15

// 🧩 Your challenge: change Quicksort.QuickSort(int[] a, int lo, int hi) to use a RANDOM pivot.
//    Hint: swap a random item in [lo..hi] into a[hi] before calling Partition.
//    Post your answer in the YouTube comments!
