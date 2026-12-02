# AlgoSharp

**Algorithms, animated — with real C# code.**

Source code for the [AlgoSharp YouTube channel](https://www.youtube.com/@algosharp): short visual lessons on algorithms and data structures for .NET developers, plus coding-interview prep.

| # | Episode | Video | Code |
|---|---------|-------|------|
| 1 | Binary Search | [Watch](https://youtu.be/VIDEO_ID_1) | [Ep01-BinarySearch](Ep01-BinarySearch) |
| 2 | Selection Sort & Arrays vs Linked Lists | [Watch](https://youtu.be/VIDEO_ID_2) | [Ep02-SelectionSort](Ep02-SelectionSort) |

## Run the code

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/samanelf/AlgoSharp.git
cd AlgoSharp
dotnet run --project Ep01-BinarySearch
dotnet run --project Ep02-SelectionSort
```

## What's inside

**Episode 1 — Binary Search**
- Iterative and recursive binary search
- The `(low + high) / 2` overflow bug and the safe fix
- `Array.BinarySearch` and the `~` insert-position trick
- Interview: first occurrence in an array with duplicates
- Interview: search in a rotated sorted array

**Episode 2 — Selection Sort**
- `List<T>` vs `LinkedList<T>`: insert, read, and how `List<T>` grows
- Selection sort with a tuple swap, plus a version that counts comparisons and swaps
- Why it's O(n²), and how `Array.Sort` (introsort) and LINQ `OrderBy` (stable) compare
- Interview: is selection sort stable?
- Bonus: the k smallest items in O(n · k)

## Challenges

Every episode ends with a small challenge. Post your answer in the YouTube comments, or open a pull request in a `solutions/` folder.

## Community

- YouTube: [@algosharp](https://www.youtube.com/@algosharp)
- Telegram: [t.me/algosharp](https://t.me/algosharp)

MIT licensed.
