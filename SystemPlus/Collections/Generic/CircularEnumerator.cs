namespace SystemPlus.Collections.Generic
{
    /// <summary>
    /// Iterates through a list, going back to the start when at the end
    /// </summary>
    public class CircularEnumerator<T>
    {
        int currentPosition;
        readonly List<T> items;

        public CircularEnumerator(IEnumerable<T> items)
        {
            this.items = new List<T>(items);
        }

        public void GoToRandomPosition(Random random)
        {
            if (random == null)
                throw new ArgumentNullException(nameof(random));

            currentPosition = random.Next(0, items.Count);
        }

        public T Next()
        {
            ThrowIfEmpty();

            T item = items[currentPosition];

            currentPosition++;
            CheckPos();

            return item;
        }

        /// <summary>
        /// Steps back and returns that item, so calling Previous() after Next() returns the same item again
        /// </summary>
        public T Previous()
        {
            ThrowIfEmpty();

            currentPosition--;
            CheckPos();

            return items[currentPosition];
        }

        void ThrowIfEmpty()
        {
            if (items.Count == 0)
                throw new InvalidOperationException("The collection is empty.");
        }

        public int Count
        {
            get { return items.Count; }
        }

        void CheckPos()
        {
            if (currentPosition >= items.Count)
                currentPosition = 0;
            if (currentPosition < 0)
                currentPosition = items.Count - 1;
        }
    }
}