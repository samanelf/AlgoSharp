using AlgoSharp.Ep02;

// AlgoSharp — Episode 2: Selection Sort + Arrays vs Linked Lists
// Run:  dotnet run --project Ep02-SelectionSort

Console.WriteLine("=== Arrays vs linked lists ===");
var array = new List<int> { 3, 8, 12, 20, 25, 31, 40 };
array.Insert(3, 15);                              // shifts 20, 25, 31, 40 one place right: O(n)
Console.WriteLine($"List<T> after Insert:       {string.Join(", ", array)}");
Console.WriteLine($"List<T>[4] (instant, O(1)): {array[4]}");

var linked = new LinkedList<int>(new[] { 3, 8, 12, 20, 25 });
var node12 = linked.Find(12)!;
linked.AddAfter(node12, 15);                      // just rewires two links: O(1)
Console.WriteLine($"LinkedList<T> after AddAfter: {string.Join(", ", linked)}");
Console.WriteLine($"5th item (walks the list, O(n)): {linked.ElementAt(4)}");

var growing = new List<int>();
int lastCapacity = -1;
for (int x = 0; x < 20; x++)
{
    growing.Add(x);
    if (growing.Capacity != lastCapacity)
    {
        Console.WriteLine($"Count {growing.Count,2} -> Capacity {growing.Capacity}");   // 4, 8, 16, 32
        lastCapacity = growing.Capacity;
    }
}

Console.WriteLine();
Console.WriteLine("=== Selection sort ===");
int[] numbers = { 29, 10, 14, 37, 13, 5, 42, 21 };
var (comparisons, swaps) = SelectionSort.SortAndCount(numbers);
Console.WriteLine($"Sorted: {string.Join(", ", numbers)}");
Console.WriteLine($"Comparisons: {comparisons}  (n(n-1)/2 = {numbers.Length * (numbers.Length - 1) / 2})"); // 28
Console.WriteLine($"Swaps: {swaps}  (at most n - 1 = {numbers.Length - 1})");

Console.WriteLine();
Console.WriteLine("=== How fast n² grows ===");
foreach (long n in new long[] { 10, 1_000, 1_000_000 })
{
    long selection = n * (n - 1) / 2;
    long nLogN = (long)(n * Math.Log2(n));
    Console.WriteLine($"n = {n,9:N0}   n²/2 ≈ {selection,19:N0}   n log n ≈ {nLogN,12:N0}");
}

Console.WriteLine();
Console.WriteLine("=== What .NET actually uses ===");
int[] arr = { 29, 10, 14, 37, 13, 5, 42, 21 };
Array.Sort(arr);                                  // introsort: O(n log n), NOT stable
Console.WriteLine($"Array.Sort: {string.Join(", ", arr)}");

var people = new[]
{
    new Person("Sara", 30), new Person("Ali", 25), new Person("Mina", 30), new Person("Reza", 25),
};
var byAge = people.OrderBy(p => p.Age);           // LINQ OrderBy is a STABLE sort
Console.WriteLine($"OrderBy(Age), stable: {string.Join(", ", byAge)}");   // Ali, Reza, Sara, Mina

Console.WriteLine();
Console.WriteLine("=== Interview: is selection sort stable? ===");
var cards = new[] { new Tagged(4, "a"), new Tagged(2, ""), new Tagged(4, "b"), new Tagged(1, "") };
SelectionSort.SortBy(cards, c => c.Value);
Console.WriteLine($"Result: {string.Join(", ", cards)}");   // 1, 2, 4b, 4a  -> 4a and 4b flipped: NOT stable

Console.WriteLine();
Console.WriteLine("=== Bonus: the 3 smallest ===");
int[] data = { 33, 7, 58, 21, 90, 3, 47, 15, 72, 40 };
Console.WriteLine($"SmallestK(3): {string.Join(", ", SelectionSort.SmallestK(data, 3))}");  // 3, 7, 15

// 🧩 Your challenge: change ONE character in SelectionSort.Sort so it sorts in DESCENDING order.
//    Post your answer in the YouTube comments!

record Person(string Name, int Age)
{
    public override string ToString() => $"{Name}({Age})";
}

record Tagged(int Value, string Tag)
{
    public override string ToString() => $"{Value}{Tag}";
}
