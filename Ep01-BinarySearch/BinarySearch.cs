namespace AlgoSharp.Ep01;

/// <summary>
/// AlgoSharp — Episode 1: Binary Search.
/// Every method expects a list sorted in ascending order.
/// </summary>
public static class BinarySearch
{
    /// <summary>
    /// Classic iterative binary search. Returns the index of <paramref name="target"/>, or -1.
    /// </summary>
    public static int Search(int[] items, int target)
    {
        int low = 0, high = items.Length - 1;
        while (low <= high)
        {
            int mid = low + (high - low) / 2;   // safe middle: never overflows
            int guess = items[mid];
            if (guess == target) return mid;
            if (guess < target) low = mid + 1;
            else high = mid - 1;
        }
        return -1;
    }

    /// <summary>
    /// The version from the start of the episode. It works for normal arrays,
    /// but (low + high) can overflow int when the indexes are above ~1 billion.
    /// Kept here only to show the bug — use <see cref="Search"/> instead.
    /// </summary>
    public static int SearchWithOverflowBug(int[] items, int target)
    {
        int low = 0, high = items.Length - 1;
        while (low <= high)
        {
            int mid = (low + high) / 2;         // ⚠ can overflow
            int guess = items[mid];
            if (guess == target) return mid;
            if (guess < target) low = mid + 1;
            else high = mid - 1;
        }
        return -1;
    }

    /// <summary>
    /// Recursive version. Each call searches only one half, so the depth is about log2(n).
    /// </summary>
    public static int SearchRecursive(int[] a, int target, int low, int high)
    {
        if (low > high) return -1;
        int mid = low + (high - low) / 2;
        if (a[mid] == target) return mid;
        return a[mid] < target
            ? SearchRecursive(a, target, mid + 1, high)
            : SearchRecursive(a, target, low, mid - 1);
    }

    /// <summary>
    /// Interview question 1: the array has duplicates — return the index of the FIRST
    /// occurrence of <paramref name="target"/>, or -1.
    /// The only change: when we find the target, remember it and keep searching left.
    /// </summary>
    public static int FindFirst(int[] items, int target)
    {
        int low = 0, high = items.Length - 1, answer = -1;
        while (low <= high)
        {
            int mid = low + (high - low) / 2;
            int guess = items[mid];
            if (guess == target) { answer = mid; high = mid - 1; }
            else if (guess < target) low = mid + 1;
            else high = mid - 1;
        }
        return answer;
    }

    /// <summary>
    /// Interview question 2: search a sorted array that has been rotated,
    /// e.g. { 40, 45, 56, 62, 71, 77, 84, 2, 5, 8, 12, 16, 23 } (values must be distinct).
    /// Trick: one half is always sorted. Check whether the target is inside that half;
    /// if it is, keep it — otherwise drop it.
    /// </summary>
    public static int SearchRotated(int[] a, int target)
    {
        int low = 0, high = a.Length - 1;
        while (low <= high)
        {
            int mid = low + (high - low) / 2;
            if (a[mid] == target) return mid;

            if (a[low] <= a[mid])                       // left half is sorted
            {
                if (a[low] <= target && target < a[mid]) high = mid - 1;
                else low = mid + 1;
            }
            else                                        // right half is sorted
            {
                if (a[mid] < target && target <= a[high]) low = mid + 1;
                else high = mid - 1;
            }
        }
        return -1;
    }
}
