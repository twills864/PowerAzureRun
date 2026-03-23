using Autypo;
using Autypo.Configuration;
using AzureConfigParser;
using PowerAzureRun.Shared.Extensions;
using PowerAzureRun.Shared.Util;
using Wox.Plugin;

namespace Community.PowerToys.Run.Plugin.PowerAzureRun.Classes;

public class AutoCompleteHelper
{
    private IAutypoComplete Autocomplete { get; set; }

    public AutoCompleteHelper(IEnumerable<string> words)
    {
        Autocomplete = AutypoUtil.CreateCompleteSynchronously(config => config
           .WithDataSource(words)
           .WithEagerLoading()
           .WithIndex(s => s, index => index.AddMinimumLengthQueryFilter(1))
       );
    }

    /// <summary>
    /// Searches for autocomplete suggestions based on the last term in the query,
    /// while excluding any previously entered terms.
    /// </summary>
    /// <returns><example><code>Complete("a dev keyvault backscrat") == ["BackScratcher"]</code></example></returns>
    public IEnumerable<string> Complete(Query query, AutypoSearchContext? context = null)
    {
        (string[] previousTerms, string lastTerm) = query.SplitLastTerm();

        var ret = Autocomplete.Complete(lastTerm, context)
            .Where(x => !previousTerms.Contains(x, StringComparer.OrdinalIgnoreCase))
            .ToDbList();
        return ret;
    }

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
        "plugin_reload", // Reload the configuration
        "plugin_config", // Open the config of this plugin

        "dev",
        "qa",
        "ut",
        "prod",

        "folder",
        "sln",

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
