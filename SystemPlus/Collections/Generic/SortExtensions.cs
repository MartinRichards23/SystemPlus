namespace SystemPlus.Collections.Generic
{
    /// <summary>
    /// Extensions methods for sorting collections
    /// </summary>
    public static class SortExtensions
    {
        /// <summary>
        /// Randomise the order of a collection
        /// </summary>
        public static void Shuffle<T>(this IList<T> list, Random rand)
        {
            ArgumentNullException.ThrowIfNull(list);
            ArgumentNullException.ThrowIfNull(rand);

            int n = list.Count;
            while (n > 1)
            {
                n--;
                int k = rand.Next(n + 1);
                T value = list[k];
                list[k] = list[n];
                list[n] = value;
            }
        }

        /// <summary>
        /// Sorts the list based on IComparable. The sort is stable: equal items keep their relative order.
        /// </summary>
        public static void SortItems<T>(this IList<T> list) where T : IComparable<T>
        {
            ArgumentNullException.ThrowIfNull(list);

            SortStable(list, Comparer<T>.Default);
        }

        /// <summary>
        /// Sorts the list using a Comparer. The sort is stable: equal items keep their relative order.
        /// </summary>
        public static void SortItems<T>(this IList<T> list, IComparer<T> comparer)
        {
            ArgumentNullException.ThrowIfNull(list);
            ArgumentNullException.ThrowIfNull(comparer);

            SortStable(list, comparer);
        }

        /// <summary>
        /// Sorts the list using a function. The sort is stable: equal items keep their relative order.
        /// </summary>
        public static void SortItems<T>(this IList<T> list, Func<T, T, int> compareFunc)
        {
            ArgumentNullException.ThrowIfNull(list);
            ArgumentNullException.ThrowIfNull(compareFunc);

            SortStable(list, Comparer<T>.Create(new Comparison<T>(compareFunc)));
        }

        static void SortStable<T>(IList<T> list, IComparer<T> comparer)
        {
            // OrderBy is a stable sort, unlike List<T>.Sort / Array.Sort
            T[] sorted = list.OrderBy(item => item, comparer).ToArray();

            for (int i = 0; i < sorted.Length; i++)
                list[i] = sorted[i];
        }

        /// <summary>
        /// Inserts an item into an already sorted list, after any equal items
        /// </summary>
        public static void InsertSorted<T>(this IList<T> list, T item) where T : IComparable<T>
        {
            ArgumentNullException.ThrowIfNull(list);

            InsertSortedCore(list, item, Comparer<T>.Default);
        }

        /// <summary>
        /// Inserts an item into an already sorted list, after any equal items
        /// </summary>
        public static void InsertSorted<T>(this IList<T> list, T item, IComparer<T> comparer)
        {
            ArgumentNullException.ThrowIfNull(list);
            ArgumentNullException.ThrowIfNull(comparer);

            InsertSortedCore(list, item, comparer);
        }

        /// <summary>
        /// Inserts an item into an already sorted list, after any equal items
        /// </summary>
        public static void InsertSorted<T>(this IList<T> list, T item, Func<T, T, int> compareFunc)
        {
            ArgumentNullException.ThrowIfNull(list);
            ArgumentNullException.ThrowIfNull(compareFunc);

            InsertSortedCore(list, item, Comparer<T>.Create(new Comparison<T>(compareFunc)));
        }

        static void InsertSortedCore<T>(IList<T> list, T item, IComparer<T> comparer)
        {
            // binary search for the first element greater than item
            int lo = 0;
            int hi = list.Count;

            while (lo < hi)
            {
                int mid = lo + ((hi - lo) / 2);

                if (comparer.Compare(list[mid], item) > 0)
                    hi = mid;
                else
                    lo = mid + 1;
            }

            list.Insert(lo, item);
        }
    }
}
