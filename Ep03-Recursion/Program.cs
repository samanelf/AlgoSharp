using AlgoSharp.Ep03;

// AlgoSharp — Episode 3: Recursion
// Run:  dotnet run --project Ep03-Recursion

Console.WriteLine("=== Countdown (base case + recursive case) ===");
Recursion.Countdown(3);                                  // 3, 2, 1

Console.WriteLine();
Console.WriteLine("=== Factorial ===");
Console.WriteLine($"Factorial(4)  = {Recursion.Factorial(4)}");      // 24
Console.WriteLine($"Factorial(20) = {Recursion.Factorial(20):N0}");  // 2,432,902,008,176,640,000

Console.WriteLine();
Console.WriteLine("=== Searching folders ===");
// Build the folder tree from the video in a temp folder, so the demo runs anywhere.
string root = Path.Combine(Path.GetTempPath(), "AlgoSharp-MyApp");
if (Directory.Exists(root)) Directory.Delete(root, recursive: true);
foreach (var file in new[]
{
    "src/Program.cs", "src/Services/PaymentService.cs", "src/Services/Internal/Helper.cs",
    "src/Models/User.cs", "tests/Tests.cs", "README.md",
})
{
    string path = Path.Combine(root, file);
    Directory.CreateDirectory(Path.GetDirectoryName(path)!);
    File.WriteAllText(path, "// demo");
}

Console.WriteLine("Recursive:");
foreach (var f in Recursion.FindFiles(root))
    Console.WriteLine("  " + Path.GetRelativePath(root, f));

Console.WriteLine("Iterative (own Stack<T>):");
foreach (var f in Recursion.FindFilesIterative(root))
    Console.WriteLine("  " + Path.GetRelativePath(root, f));

int builtIn = Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories).Count();
Console.WriteLine($"Built-in Directory.EnumerateFiles found {builtIn} files");   // 5

Console.WriteLine();
Console.WriteLine("=== The Fibonacci trap ===");
Recursion.Calls = 0;
Console.WriteLine($"FibNaive(5)  = {Recursion.FibNaive(5)}  ({Recursion.Calls} calls)");     // 5 (15 calls)
Recursion.Calls = 0;
Console.WriteLine($"FibNaive(30) = {Recursion.FibNaive(30):N0}  ({Recursion.Calls:N0} calls)"); // 832,040 (2,692,537 calls)
Console.WriteLine($"Fib(50) with memoization = {Recursion.Fib(50):N0}");                      // 12,586,269,025

Console.WriteLine();
Console.WriteLine("=== Interview: palindrome ===");
foreach (var word in new[] { "racecar", "level", "algosharp", "a", "" })
    Console.WriteLine($"IsPalindrome(\"{word}\") = {Recursion.IsPalindrome(word)}");

// ⚠ Stack overflow: Recursion.Countdown(10_000_000) would most likely crash the whole process
//   with a StackOverflowException, which can't be caught with try/catch. Don't run it here!

// 🧩 Your challenge: write `static int Sum(int[] items)` recursively, with no loops.
//    What's the base case? Post your answer in the YouTube comments!
