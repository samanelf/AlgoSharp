namespace AlgoSharp.Ep03;

/// <summary>
/// AlgoSharp — Episode 3: Recursion.
/// </summary>
public static class Recursion
{
    /// <summary>Counts down to 1. Base case: n &lt;= 0. Recursive case: n - 1.</summary>
    public static void Countdown(int n)
    {
        if (n <= 0) return;          // base case: when to stop
        Console.WriteLine(n);
        Countdown(n - 1);            // recursive case: a smaller problem
    }

    /// <summary>n! = n × (n-1) × … × 1. Overflows long above 20!.</summary>
    public static long Factorial(int n)
    {
        if (n <= 1) return 1;
        return n * Factorial(n - 1);
    }

    /// <summary>
    /// Recursive folder search: files in this folder, then the same search in every subfolder.
    /// The base case is hidden: a folder with no subfolders makes no more calls.
    /// </summary>
    public static IEnumerable<string> FindFiles(string dir, string pattern = "*.cs")
    {
        foreach (var file in Directory.GetFiles(dir, pattern))
            yield return file;
        foreach (var sub in Directory.GetDirectories(dir))
            foreach (var file in FindFiles(sub, pattern))
                yield return file;
    }

    /// <summary>
    /// Same search without recursion: a loop with our own Stack&lt;string&gt;.
    /// The stack lives on the heap, so very deep folder trees can't overflow the call stack.
    /// (Order of results can differ from the recursive version.)
    /// </summary>
    public static IEnumerable<string> FindFilesIterative(string root, string pattern = "*.cs")
    {
        var stack = new Stack<string>();
        stack.Push(root);
        while (stack.Count > 0)
        {
            var dir = stack.Pop();
            foreach (var file in Directory.GetFiles(dir, pattern))
                yield return file;
            foreach (var sub in Directory.GetDirectories(dir))
                stack.Push(sub);
        }
    }

    /// <summary>Counts calls made by <see cref="FibNaive"/>.</summary>
    public static long Calls;

    /// <summary>The "beautiful" version: exponential time, because it recomputes the same values.</summary>
    public static long FibNaive(int n)
    {
        Calls++;
        return n <= 1 ? n : FibNaive(n - 1) + FibNaive(n - 2);
    }

    private static readonly Dictionary<int, long> memo = new();

    /// <summary>Memoized Fibonacci: each value is computed once, so it's O(n).</summary>
    public static long Fib(int n)
    {
        if (n <= 1) return n;
        if (memo.TryGetValue(n, out var v)) return v;
        return memo[n] = Fib(n - 1) + Fib(n - 2);
    }

    /// <summary>
    /// Interview question: compare the outer letters, then check the word in between.
    /// Base case: 0 or 1 letters is always a palindrome.
    /// </summary>
    public static bool IsPalindrome(string s) =>
        s.Length <= 1 || (s[0] == s[^1] && IsPalindrome(s[1..^1]));
}
