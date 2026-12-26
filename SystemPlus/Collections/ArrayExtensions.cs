namespace SystemPlus.Collections
{
    /// <summary>
    /// Array extension methods
    /// </summary>
    public static class ArrayExtensions
    {
        /// <summary>
        /// Gets the item at the given index, or <paramref name="defaultVal"/> if the index is out of range
        /// </summary>
        public static T GetValueOrDefault<T>(this T[] array, int index, T defaultVal)
        {
            ArgumentNullException.ThrowIfNull(array);

            if (index < 0 || index >= array.Length)
                return defaultVal;

            return array[index];
        }
    }
}
