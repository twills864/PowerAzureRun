using Wox.Plugin;

namespace PowerAzureRun.Shared.Extensions;

public static class QueryExtensions
{
    public static string LastTerm(this Query query)
    {
        var terms = query.Terms;
        if (terms.Count == 0)
            return "";

        var lastTerm = terms[^1];
        return lastTerm;
    }

    /// <summary>
    /// Does not include the <see cref="Query.ActionKeyword"/> at the start of the search,
    /// due to the fact that <see cref="Query.Terms"/> excludes this term.<br/><br/>
    /// </summary>
    /// <returns><example><code>SplitLastTerm("a dev keyvault backscrat") == (["dev", "keyvault"], "backscrat")</code></example></returns>
    public static (string[] previousTerms, string lastTerm) SplitLastTerm(this Query query)
    {
        var terms = query.Terms;
        if (terms.Count == 0)
            return ([], "");

        return (terms.SkipLast(1).ToArray(), terms[^1]);
    }

    public static string ToTitle(this Query query, string found)
    {
        (string[] previousTerms, string lastTerm) = query.SplitLastTerm();
        IEnumerable<string> terms = [..previousTerms, found];

        string ret = string.Join(" ", terms);
        return ret;
    }
}
