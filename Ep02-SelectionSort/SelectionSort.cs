namespace AlgoSharp.Ep02;

/// <summary>
/// AlgoSharp — Episode 2: Selection Sort.
/// </summary>
public static class SelectionSort
{
    /// <summary>
    /// Sorts the array in place, ascending.
    /// O(n²) comparisons, but at most n − 1 swaps.
    /// </summary>
    public static void Sort(int[] items)
    {
        for (int i = 0; i < items.Length - 1; i++)
        {
            int min = i;
            for (int j = i + 1; j < items.Length; j++)
            {
                if (items[j] < items[min]) min = j;
            }
            (items[i], items[min]) = (items[min], items[i]);   // tuple swap
        }
    }

    /// <summary>
    /// Same algorithm, counting the work it does.
    /// </summary>
    public static (int Comparisons, int Swaps) SortAndCount(int[] items)
    {
        int comparisons = 0, swaps = 0;
        for (int i = 0; i < items.Length - 1; i++)
        {
            int min = i;
            for (int j = i + 1; j < items.Length; j++)
            {
                comparisons++;
                if (items[j] < items[min]) min = j;
            }
            if (min != i)
            {
                (items[i], items[min]) = (items[min], items[i]);
                swaps++;
            }
        }
        return (comparisons, swaps);
    }

    /// <summary>
    /// Generic version that sorts by a key. Used to show that selection sort is NOT stable.
    /// </summary>
    public static void SortBy<T>(T[] items, Func<T, int> key)
    {
        for (int i = 0; i < items.Length - 1; i++)
        {
            int min = i;
            for (int j = i + 1; j < items.Length; j++)
            {
                if (key(items[j]) < key(items[min])) min = j;
            }
            (items[i], items[min]) = (items[min], items[i]);
        }
    }

    /// <summary>
    /// Bonus question: the k smallest items. Selection sort locks in the smallest items first,
    /// so we simply stop after k passes: O(n · k) instead of O(n²).
    /// Returns a new array; the input is not changed.
    /// </summary>
    public static int[] SmallestK(int[] items, int k)
    {
        var a = (int[])items.Clone();
        k = Math.Min(k, a.Length);
        for (int i = 0; i < k; i++)
        {
            int min = i;
            for (int j = i + 1; j < a.Length; j++)
            {
                if (a[j] < a[min]) min = j;
            }
            (a[i], a[min]) = (a[min], a[i]);
        }
        return a[..k];
    }
}
