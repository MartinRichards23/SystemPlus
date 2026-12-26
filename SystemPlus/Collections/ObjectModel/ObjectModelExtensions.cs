using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace SystemPlus.Collections.ObjectModel
{
    public static class ObjectModelExtensions
    {
        public static KeyedCollection<T> ToKeyedCollection<T>(this IEnumerable<T> list) where T : IKeyed
        {
            KeyedCollection<T> items = new KeyedCollection<T>();
            items.AddRange(list);

            return items;
        }

        public static KeyedIntCollection<T> ToKeyedIntCollection<T>(this IEnumerable<T> list) where T : IKeyedInt
        {
            KeyedIntCollection<T> items = new KeyedIntCollection<T>();
            items.AddRange(list);

            return items;
        }

        public static KeyedGuidCollection<T> ToKeyedGuidCollection<T>(this IEnumerable<T> list) where T : IGuid
        {
            KeyedGuidCollection<T> items = new KeyedGuidCollection<T>();
            items.AddRange(list);

            return items;
        }

        /// <summary>
        /// Applies a change event raised by a source collection to <paramref name="target"/>, keeping it in sync.
        /// </summary>
        /// <param name="source">
        /// The collection that raised the event. Reset events carry no items, so this is used to repopulate the target;
        /// if null, a Reset simply clears the target.
        /// </param>
        public static void ProcessChangedEvent<T>(this ObservableCollection<T> target, NotifyCollectionChangedEventArgs e, IEnumerable<T>? source = null)
        {
            ArgumentNullException.ThrowIfNull(target);
            ArgumentNullException.ThrowIfNull(e);

            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    InsertItems(target, e.NewItems, e.NewStartingIndex);
                    break;

                case NotifyCollectionChangedAction.Move:
                    int moveCount = e.OldItems?.Count ?? 0;
                    if (moveCount == 1)
                    {
                        target.Move(e.OldStartingIndex, e.NewStartingIndex);
                    }
                    else
                    {
                        List<T> items = target.Skip(e.OldStartingIndex).Take(moveCount).ToList();
                        for (int i = 0; i < moveCount; i++)
                            target.RemoveAt(e.OldStartingIndex);

                        for (int i = 0; i < items.Count; i++)
                            target.Insert(e.NewStartingIndex + i, items[i]);
                    }
                    break;

                case NotifyCollectionChangedAction.Remove:
                    RemoveItems(target, e.OldItems, e.OldStartingIndex);
                    break;

                case NotifyCollectionChangedAction.Replace:
                    int index = e.OldStartingIndex;
                    if (index < 0 && e.OldItems is { Count: > 0 })
                        index = target.IndexOf((T)e.OldItems[0]!);

                    RemoveItems(target, e.OldItems, e.OldStartingIndex);
                    InsertItems(target, e.NewItems, index);
                    break;

                case NotifyCollectionChangedAction.Reset:
                    // snapshot first in case source and target share underlying data
                    List<T>? current = source?.ToList();

                    target.Clear();

                    if (current != null)
                    {
                        foreach (T item in current)
                            target.Add(item);
                    }
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(e), e.Action, "Unknown collection change action.");
            }
        }

        static void InsertItems<T>(ObservableCollection<T> target, IList? items, int index)
        {
            if (items == null)
                return;

            for (int i = 0; i < items.Count; i++)
            {
                T item = (T)items[i]!;

                // index is -1 when the source didn't specify a position
                if (index < 0)
                    target.Add(item);
                else
                    target.Insert(index + i, item);
            }
        }

        static void RemoveItems<T>(ObservableCollection<T> target, IList? items, int index)
        {
            if (items == null)
                return;

            for (int i = 0; i < items.Count; i++)
            {
                if (index < 0)
                    target.Remove((T)items[i]!);
                else
                    target.RemoveAt(index);
            }
        }
    }
}