namespace PowerAzureRun.Shared.Extensions;

public static class EnumerableExtensions
{
    extension<T>(IEnumerable<T> source)
    {
        /// <summary>
        /// Calls `<c>source.ToList()</c>` in <c>Debug</c> for debugger display viewing.
        /// </summary>
        /// <returns>
        ///     * <c>Debug</c>: `<c>source.ToList();</c>`<br/>
        ///     * <c>Release</c>: `<c>source;</c>`
        /// </returns>
        public IEnumerable<T> ToDbList()
        {
#if DEBUG
            return source.ToList();
#else
            return source;
#endif
        }
    }

    extension<T>(HashSet<T> hashSet)
    {
        public IEnumerable<T> AddRange(IEnumerable<T> range)
        {
            foreach (var item in range)
                hashSet.Add(item);

            return range;
        }
    }
}
