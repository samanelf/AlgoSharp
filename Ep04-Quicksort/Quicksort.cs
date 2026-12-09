namespace AlgoSharp.Ep04;

/// <summary>
/// AlgoSharp — Episode 4: Divide &amp; Conquer and Quicksort.
/// </summary>
public static class Quicksort
{
    /// <summary>
    /// Episode 3 challenge solution: sum an array recursively, with no loops.
    /// Base case: an empty array sums to 0. Recursive case: first item + sum of the rest.
    /// (items[1..] copies the array — fine for learning; see <see cref="SumFrom"/> for the index version.)
    /// </summary>
    public static int Sum(int[] items) =>
        items.Length == 0 ? 0 : items[0] + Sum(items[1..]);

    /// <summary>Same idea without copying: pass the start index instead.</summary>
    public static int SumFrom(int[] items, int start = 0) =>
        start >= items.Length ? 0 : items[start] + SumFrom(items, start + 1);

    /// <summary>
    /// Readable quicksort: pivot = first item, partition with LINQ, recurse, combine.
    /// Easy to follow, but it allocates new lists on every call.
    /// </summary>
    public static List<int> QuickSortSimple(List<int> items)
    {
        if (items.Count < 2) return items;                       // base case
        int pivot = items[0];
        var less    = items.Skip(1).Where(x => x <= pivot).ToList();
        var greater = items.Skip(1).Where(x => x > pivot).ToList();
        return [.. QuickSortSimple(less), pivot, .. QuickSortSimple(greater)];
    }

    /// <summary>
    /// In-place quicksort (Lomuto partition). No extra lists: items are swapped inside the array.
    /// Average O(n log n); worst case O(n²) when the pivots are bad (e.g. already-sorted input).
    /// </summary>
    public static void QuickSort(int[] a) => QuickSort(a, 0, a.Length - 1);

    public static void QuickSort(int[] a, int lo, int hi)
    {
        if (lo >= hi) return;
        int p = Partition(a, lo, hi);
        QuickSort(a, lo, p - 1);
        QuickSort(a, p + 1, hi);
    }

    /// <summary>
    /// Uses a[hi] as the pivot, moves smaller items to the front, puts the pivot in its final
    /// place and returns that index.
    /// </summary>
    public static int Partition(int[] a, int lo, int hi)
    {
        int pivot = a[hi], i = lo;
        for (int j = lo; j < hi; j++)
            if (a[j] < pivot) { (a[i], a[j]) = (a[j], a[i]); i++; }
        (a[i], a[hi]) = (a[hi], a[i]);
        return i;
    }

    /// <summary>
    /// Interview question: the k-th smallest item (k is 0-based) without sorting everything.
    /// After each partition the pivot is in its final index, so we only continue on one side.
    /// Average O(n). Note: it reorders the array.
    /// </summary>
    public static int QuickSelect(int[] a, int k)
    {
        if (k < 0 || k >= a.Length) throw new ArgumentOutOfRangeException(nameof(k));
        int lo = 0, hi = a.Length - 1;
        while (true)
        {
            int p = Partition(a, lo, hi);
            if (p == k) return a[p];
            if (k < p) hi = p - 1;
            else lo = p + 1;
        }
    }

    /// <summary>Counts comparisons made by the in-place quicksort, to show the worst case.</summary>
    public static long CountComparisons(int[] a)
    {
        long count = 0;
        void Sort(int lo, int hi)
        {
            while (lo < hi)
            {
                int pivot = a[hi], i = lo;
                for (int j = lo; j < hi; j++)
                {
                    count++;
                    if (a[j] < pivot) { (a[i], a[j]) = (a[j], a[i]); i++; }
                }
                (a[i], a[hi]) = (a[hi], a[i]);
                // Recurse into the smaller side, loop on the larger one: keeps the stack shallow
                // even on sorted input, so this demo can't overflow the call stack.
                if (i - lo < hi - i) { Sort(lo, i - 1); lo = i + 1; }
                else { Sort(i + 1, hi); hi = i - 1; }
            }
        }
        Sort(0, a.Length - 1);
        return count;
    }
}
