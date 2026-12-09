namespace AlgoSharp.Ep05;

/// <summary>
/// AlgoSharp — Episode 5: Hash Tables.
/// </summary>
public static class HashTables
{
    /// <summary>
    /// Episode 4 challenge solution: in-place quicksort with a random pivot.
    /// Swap a random item into a[hi]; Partition stays exactly the same.
    /// </summary>
    public static void QuickSortRandom(int[] a, int lo, int hi)
    {
        if (lo >= hi) return;
        int r = Random.Shared.Next(lo, hi + 1);
        (a[r], a[hi]) = (a[hi], a[r]);
        int p = Partition(a, lo, hi);
        QuickSortRandom(a, lo, p - 1);
        QuickSortRandom(a, p + 1, hi);
    }

    private static int Partition(int[] a, int lo, int hi)
    {
        int pivot = a[hi], i = lo;
        for (int j = lo; j < hi; j++)
            if (a[j] < pivot) { (a[i], a[j]) = (a[j], a[i]); i++; }
        (a[i], a[hi]) = (a[hi], a[i]);
        return i;
    }

    /// <summary>
    /// Interview question: return the indices of two numbers that add up to <paramref name="target"/>.
    /// One pass with a Dictionary (number → index): O(n) instead of O(n²).
    /// </summary>
    public static (int, int) TwoSum(int[] nums, int target)
    {
        var seen = new Dictionary<int, int>();
        for (int i = 0; i < nums.Length; i++)
        {
            if (seen.TryGetValue(target - nums[i], out int j))
                return (j, i);
            seen[nums[i]] = i;
        }
        return (-1, -1);
    }
}

/// <summary>
/// A tiny hash table with chaining, to show the idea behind Dictionary.
/// Real code: use Dictionary&lt;TKey, TValue&gt; — it's faster and battle-tested.
/// </summary>
public class SimpleHashMap<TKey, TValue> where TKey : notnull
{
    private List<(TKey Key, TValue Value)>[] buckets = NewBuckets(8);
    public int Count { get; private set; }
    public int Capacity => buckets.Length;
    public double LoadFactor => (double)Count / buckets.Length;

    private static List<(TKey, TValue)>[] NewBuckets(int n)
    {
        var b = new List<(TKey, TValue)>[n];
        for (int i = 0; i < n; i++) b[i] = new();
        return b;
    }

    // index = hash(key) % size  (masking off the sign bit so it's never negative)
    private int IndexFor(TKey key, int size) => (key.GetHashCode() & 0x7FFFFFFF) % size;

    public void Set(TKey key, TValue value)
    {
        var bucket = buckets[IndexFor(key, buckets.Length)];
        for (int i = 0; i < bucket.Count; i++)
        {
            if (EqualityComparer<TKey>.Default.Equals(bucket[i].Key, key))
            {
                bucket[i] = (key, value);          // update
                return;
            }
        }
        bucket.Add((key, value));                  // chaining: just add to the slot's list
        Count++;
        if (LoadFactor > 0.75) Resize();
    }

    public bool TryGet(TKey key, out TValue value)
    {
        foreach (var (k, v) in buckets[IndexFor(key, buckets.Length)])
        {
            if (EqualityComparer<TKey>.Default.Equals(k, key)) { value = v; return true; }
        }
        value = default!;
        return false;
    }

    /// <summary>Allocate about twice the slots and re-insert every item: O(n), but rare.</summary>
    private void Resize()
    {
        var bigger = NewBuckets(buckets.Length * 2);
        foreach (var bucket in buckets)
            foreach (var (k, v) in bucket)
                bigger[IndexFor(k, bigger.Length)].Add((k, v));
        buckets = bigger;
    }
}
