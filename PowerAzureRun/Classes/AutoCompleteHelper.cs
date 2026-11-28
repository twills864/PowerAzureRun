using PowerAzureRun.AzureConfigParser;
using PowerAzureRun.Shared.Extensions;
using Wox.Plugin;

namespace Community.PowerToys.Run.Plugin.PowerAzureRun.Classes;

public class AutoCompleteHelper
{
    public const int MaxResults = 10;
    private IEnumerable<string> Autocomplete { get; set; }
    public int Count => Autocomplete.Count();

    public AutoCompleteHelper(IEnumerable<string> words)
    {
        Autocomplete = [.. words];
    }

    /// <summary>
    /// Searches for autocomplete suggestions based on the last term in the query, while excluding any previously entered terms.
    /// </summary>
    /// <returns><example><code>Complete("a dev keyvault backscrat") == ["BackScratcher"]</code></example></returns>
    public IEnumerable<string> Complete(Query query, int maxResults = MaxResults)
    {
        (string[] previousTerms, string lastTerm) = query.SplitLastTerm();

        var ret = Autocomplete
            .Select(term => new { Term = term, IndexOf = term.IndexOf(lastTerm, StringComparison.OrdinalIgnoreCase) })
            .Where(result => result.IndexOf >= 0 && !previousTerms.Contains(result.Term, StringComparer.OrdinalIgnoreCase))
            .OrderBy(result => result.IndexOf).ThenBy(result => result.Term)
            .Select(result => result.Term)
            .Take(maxResults)
            .ToDbList();

        return ret;
    }
    public IEnumerable<string> Complete(string query, int maxResults = MaxResults) => Complete(new Query(query), maxResults);

    public static AutoCompleteHelper LoadFromConfig()
    {
        var tools = AzureConfig.ToolSuites;
        var toolNames = tools.Select(x => x.ToolName.Replace(" ", ""));
        var linkKeys = AzureConfig.GetRegisteredLinkKeys();
        var words = GetSearchWords(toolNames, linkKeys);
        var ret = new AutoCompleteHelper(words);
        return ret;
    }

    private static readonly string[] SearchWords = [
        // Plugin commands
        "plugin_reload", // Reload the configuration
        "plugin_config", // Open the config of this plugin

        // Environments
        "dev",
        "qa",
        "ut",
        "prod",

        // Local files
        "folder",
        "sln",

        // Dev Ops
        "repo",
        "commits",
        "pushes",
        "branches",
        "tags",
        "pullrequests",
        "pipelines",
        "releases",
    ];
    public static IEnumerable<string> GetSearchWords(IEnumerable<string> toolNames, IEnumerable<string> linkKeys)
    {
        return [..SearchWords, ..toolNames, ..linkKeys];
    }
}
