namespace PowerAzureRun.Shared.Extensions;

public static class EnumerableExtensions
{
    public static IEnumerable<T> ToDbList<T>(this IEnumerable<T> values)
    {
#if DEBUG
        return values.ToList();
#else
    return values;
#endif
    }

    public static IEnumerable<T> AddRange<T>(this HashSet<T> hashSet, IEnumerable<T> range)
    {
        foreach (var item in range)
            hashSet.Add(item);

        return range;
    }
}
