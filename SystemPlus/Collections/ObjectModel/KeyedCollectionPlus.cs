using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;

namespace SystemPlus.Collections.ObjectModel
{
    /// <summary>
    /// Adds extra functionality to KeyedCollection
    /// </summary>
    [Serializable]
    public abstract class KeyedCollectionPlus<TKey, TItem> : KeyedCollection<TKey, TItem> where TKey : notnull
    {
        public virtual void Sort()
        {
            List<TItem> list = (List<TItem>)Items;
            list.Sort();
        }

        public virtual void Sort(Comparison<TItem> comparer)
        {
            List<TItem> list = (List<TItem>)Items;
            list.Sort(comparer);
        }

        public virtual void Sort(IComparer<TItem> comparer)
        {
            List<TItem> list = (List<TItem>)Items;
            list.Sort(comparer);
        }

        public void AddRange(IEnumerable<TItem> items)
        {
            if (items != null)
            {
                foreach (TItem item in items)
                {
                    Add(item);
                }
            }
        }

        public void TryAddRange(IEnumerable<TItem> items)
        {
            if (items != null)
            {
                foreach (TItem item in items)
                {
                    TryAdd(item);
                }
            }
        }

        [Obsolete("Use TryGet(key) instead.")]
        [return: MaybeNull]
        public TItem ItemOrDefault(TKey key)
        {
            return TryGet(key);
        }

        /// <summary>
        /// Removes a value and returns it
        /// </summary>
        /// <exception cref="KeyNotFoundException">No item has the given key.</exception>
        public TItem TakeValue(TKey key)
        {
            if (!TryGetValue(key, out TItem? value))
                throw new KeyNotFoundException($"The key '{key}' was not found.");

            Remove(key);
            return value;
        }

        public override string ToString()
        {
            return $"Type: {typeof(TItem).Name} Count: {Count}";
        }

        /// <summary>
        /// Adds an item if no item with same key exists already
        /// </summary>
        public bool TryAdd(TItem item)
        {
            TKey itemKey = GetKeyForItem(item);

            if (itemKey == null)
                return false;

            if (Contains(itemKey))
                return false;

            Add(item);
            return true;
        }

        /// <summary>
        /// Adds an item, or if an item with the same key exists already, replaces it in place
        /// </summary>
        public void AddOrReplace(TItem item)
        {
            TKey itemKey = GetKeyForItem(item);

            if (itemKey == null)
                throw new ArgumentException("Item key cannot be null.", nameof(item));

            int index = IndexOfKey(itemKey);

            if (index >= 0)
                this[index] = item;
            else
                Add(item);
        }

        int IndexOfKey(TKey key)
        {
            for (int i = 0; i < Items.Count; i++)
            {
                if (Comparer.Equals(GetKeyForItem(Items[i]), key))
                    return i;
            }

            return -1;
        }

        /// <summary>
        /// Gets the item with the given key, or default if not found
        /// </summary>
        public TItem? TryGet(TKey key)
        {
            return TryGetValue(key, out TItem? value) ? value : default;
        }

        [Obsolete("Use TryGetValue instead.")]
        public bool TryGet(TKey key, [MaybeNullWhen(false)] out TItem value)
        {
            return TryGetValue(key, out value);
        }

        /// <summary>
        /// Attempts to take the first item. This is O(n) as the remaining items are shifted down.
        /// </summary>
        public bool TryTake([MaybeNullWhen(false)] out TItem item)
        {
            if (Count > 0)
            {
                item = this[0];
                RemoveAt(0);
                return true;
            }

            item = default;
            return false;
        }
    }
}