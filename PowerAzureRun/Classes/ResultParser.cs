using PowerAzureRun.AzureConfigParser;
using PowerAzureRun.AzureConfigParser.Models;
using PowerAzureRun.AzureConfigParser.Models.StringSuites;
using PowerAzureRun.Shared.Extensions;
using PowerAzureRun.Shared.Util;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;

namespace Community.PowerToys.Run.Plugin.PowerAzureRun.Classes;

public class ResultParser
{
    // Plugin commands
    public bool UsePluginReload { get; set; }
    public bool UsePluginConfig { get; set; }

    // Environments
    public bool UseDev { get; set; }
    public bool UseQA { get; set; }
    public bool UseUT { get; set; }
    public bool UseProd { get; set; }

    // Local files
    public bool UseFolder { get; set; }
    public bool UseSln { get; set; }

    // Dev Ops
    public bool UseRepo { get; set; }
    public bool UseCommits { get; set; }
    public bool UsePushes { get; set; }
    public bool UseBranches { get; set; }
    public bool UseTags { get; set; }
    public bool UsePullRequests { get; set; }
    public bool UsePipelines { get; set; }
    public bool UseReleases { get; set; }

    // Registered cloud computing services, etc.
    // Ex: ["AppInsights", "KeyVault", ...]
    private List<string> UsedLinkKeys { get; set; } = new();
    public bool IsLinkUsed(string key) => UsedLinkKeys.Contains(key, StringComparer.OrdinalIgnoreCase);

    // User-configured tools
    public List<ToolSuite> UsedToolSuites { get; set; } = [];
    public string? ErrorMessage
    {
        get
        {
            if (ErrorMessages is null || !ErrorMessages.Any())
                return null;
            return string.Join(" ", ErrorMessages.Select(x => $"[{x}]"));
        }
    }
    public List<string>? ErrorMessages { get; private set; }



    public bool HasStaticAction => UsePluginConfig || UsePluginReload; // Action that needs no parameters
    public bool HasLocalAction => UseFolder || UseSln;
    
    public bool HasDevOpsAction => UseRepo || UseCommits || UsePushes || UseBranches || UseTags || UsePullRequests || UsePipelines || UseReleases;
    public bool HasLinkAction => UsedLinkKeys.Any();
    public bool HasAction => HasLocalAction || HasDevOpsAction || HasLinkAction;

    public bool HasTool => UsedToolSuites.Any();

    public bool HasEnv => UseDev || UseQA || UseUT || UseProd;
    public bool NeedsEnv => HasLinkAction || UsePipelines || UseReleases;

    /// <summary>
    /// A result is valid if: <br/>
    /// - It has a static action (an action that needs no parameters); OR: <br/>
    /// - It has a tool, an action, and no error messages; and either has an environment, or doesn't need one.
    /// </summary>
    public bool IsValid => HasStaticAction ? true
        : HasTool && HasAction && ErrorMessages is null && (HasEnv || !NeedsEnv);


    public static bool TryParseResult(Result result, out ResultParser parsed)
    {
        try
        {
            parsed = new();
            return _TryParseResult(result, out parsed);
        }
        catch
        {
            parsed = null!;
            return false;
        }
    }
    private static bool _TryParseResult(Result result, out ResultParser parsed)
    {
        parsed = new();

        var title = result.Title.ToLowerInvariant();
        var split = title.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (!split.Any())
        {
            parsed = null!;
            return false;
        }

        foreach (string term in split)
        {
            if (term == "plugin_reload")
                parsed.UsePluginReload = true;
            else if (term == "plugin_config")
                parsed.UsePluginConfig = true;

            else if (term == "dev")
                parsed.UseDev = true;
            else if (term == "qa")
                parsed.UseQA = true;
            else if (term == "ut")
                parsed.UseUT = true;
            else if (term == "prod")
                parsed.UseProd = true;

            else if (term == "folder")
                parsed.UseFolder = true;
            else if (term == "sln")
                parsed.UseSln = true;

            else if (term == "repo")
                parsed.UseRepo = true;
            else if (term == "commits")
                parsed.UseCommits = true;
            else if (term == "pushes")
                parsed.UsePushes = true;
            else if (term == "branches")
                parsed.UseBranches = true;
            else if (term == "tags")
                parsed.UseTags = true;
            else if (term == "pullrequests")
                parsed.UsePullRequests = true;
            else if (term == "pipelines")
                parsed.UsePipelines = true;
            else if (term == "releases")
                parsed.UseReleases = true;

            else if (AzureConfig.IsLinkKey(term)) // Matches "AppInsights", "KeyVault", etc.
                parsed.UsedLinkKeys.Add(term);

            else if (TryGetToolsuite(term, out ToolSuite? toolSuite)) // Matches "BackScratcher", "CatRemover", etc.
                parsed.UsedToolSuites.Add(toolSuite!);

            else
            {
                parsed.ErrorMessages ??= new();
                parsed.ErrorMessages.Add($"Unknown term {term}");
            }
        }

        return parsed.IsValid;
    }

    private static bool TryGetToolsuite(string parsedToolName, out ToolSuite? toolSuite)
    {
        toolSuite = AzureConfig.ToolSuites.Where(x => x.ToolNameSearch == parsedToolName).FirstOrDefault();
        return toolSuite != default;
    }

    public async Task OpenLinksAsync()
    {
        (List<string> fileLinks, List<string> webLinks) = GetLinksToOpen();
        if (!HasStaticAction && !fileLinks.Any() && !webLinks.Any())
        {
            MessageBox.Show("No links found.", "PowerAzureRun Error", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

#if DEBUG
        string joined = string.Join("\r\n\r\n", fileLinks.Concat(webLinks).Concat(UsePluginConfig ? [AzureConfig.LoadedConfigPath] : []));
        if (!string.IsNullOrWhiteSpace(joined)) // Could just be plugin_reload
        {
            Clipboard.SetText(joined);

            if (MessageBox.Show($"(⚠️ 𝗖𝗼𝗺𝗽𝗶𝗹𝗲 𝗶𝗻 𝗥𝗲𝗹𝗲𝗮𝘀𝗲 𝗰𝗼𝗻𝗳𝗶𝗴𝘂𝗿𝗮𝘁𝗶𝗼𝗻 𝘁𝗼 𝗱𝗶𝘀𝗮𝗯𝗹𝗲 𝗱𝗲𝗯𝘂𝗴 𝗺𝗼𝗱𝗲. ⚠️)" +
                $"\r\n\r\n(Debug mode also opens links as otherwise-blank web pages containing the link, rather than the link itself.)" +
                $"\r\n\r\n_____________________________________________" +
                $"\r\nOpening:" +
                $"\r\n\r\n{joined}", "[PowerAzureRun DEBUG]", MessageBoxButton.OKCancel, MessageBoxImage.Question, MessageBoxResult.OK) == MessageBoxResult.Cancel)
                return;
        }
#endif

        if (UsePluginReload)
        {
            AzureConfig.ReloadConfig();
            MessageBox.Show("Config reloaded 😊", "[PowerAzureRun]", MessageBoxButton.OK, MessageBoxImage.None);
            return;
        }

        await OpenWebLinks();
        await OpenFileLinks();

        async Task OpenWebLinks()
        {
            if (!webLinks.Any())
                return;

            string newWindow = webLinks.Count > 1 ? "--new-window " : "";

            if (AzureConfig.UrlDelayMs == 0)
            {
                var args = new StringBuilder(newWindow);

                foreach (var link in webLinks)
                    args.Append('"').Append(TransformLink(link)).Append("\" ");

                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = AzureConfig.ChromePath,
                        Arguments = args.ToString(),
                        UseShellExecute = false
                    });
                }
                catch (Exception ex)
                {
                    ex.Show();
                }
            }
            else
            {
                for (int i = 0; i < webLinks.Count; i++)
                {
                    string? link = webLinks[i];
                    if (!Uri.IsWellFormedUriString(link, UriKind.Absolute))
                        continue;

                    Process.Start(new ProcessStartInfo
                    {
                        FileName = AzureConfig.ChromePath,
                        Arguments = $"{newWindow}{TransformLink(link)}",
                        UseShellExecute = true
                    });
                    newWindow = "";

                    if (i != (webLinks.Count - 1))
                        await Task.Delay(AzureConfig.UrlDelayMs);
                }
            }

            
            static string TransformLink(string link)
            {
#if !DEBUG
                return link;
#else
                // In debug, display the link as text on an otherwise blank page.
                string resourceName;
                try
                {
                    resourceName = new PortalString(link).ResourceName;
                }
                catch (IndexOutOfRangeException)
                {
                    resourceName = link;
                }
                string html = $"""
<!doctype html>
<html>
    <head><meta charset="utf-8"><title>{resourceName}</title></head>
    <body style="font-family:Segoe UI;padding:24px;">
    <h2>{link}</h2>
    </body>
</html>
""".Replace("\r\n", "");
                string encoded = Uri.EscapeDataString(html);
                string transformed = $"data:text/html;charset=utf-8,{encoded}";
                return transformed;
#endif
            }
        }

        async Task OpenFileLinks()
        {
            // Open directories immediately
            foreach (var link in fileLinks.Where(Directory.Exists))
            {
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = link,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    ex.Show();
                }
            }

            // Open explorer to config, if applicable
            if (UsePluginConfig)
                AzureConfig.OpenInExplorer();

            // Small delay before opening each next solution
            for (int i = 0; i < fileLinks.Count; i++)
            {
                string? link = fileLinks[i];
                if (!File.Exists(link))
                    continue;

                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = link,
                        UseShellExecute = true
                    });

                    if (i != (fileLinks.Count - 1))
                        await Task.Delay(AzureConfig.SlnDelayMs);
                }
                catch (Exception ex)
                {
                    ex.Show();
                }
            }
        }
    }

    public (List<string> fileLinks, List<string> webLinks) GetLinksToOpen()
    {
        var fileLinks = new HashSet<string>();
        var webLinks = new HashSet<string>();

        // Adds the given link to the given set.
        void _Add(string link, HashSet<string> links)
        {
            if (string.IsNullOrWhiteSpace(link))
                return;

            // Support multiple links separated by LinkCoupler.DecoupleSeparator.
            // (Your configuration should specify these as an array, but this is how the code combines them internally.)
            var decoupled = LinkCoupler.Decouple(link);
            links.AddRange(decoupled);
        }

        // Adds the given link to the given set if the test is true.
        // Defaults to the webLinks set if no set is specified; user may override to fileLinks set.
        void AddIf(bool test, string? link, HashSet<string>? links = null)
        {
            if (!test)
                return;
            _Add(link!, links ?? webLinks);
        }

        // Adds the given portal string suite to the webLinks set if the test is true.
        void AddPortalStringSuiteIf(bool test, PortalStringSuite? suite)
        {
            if (!test || suite == null)
                return;

            AddIf(UseDev, suite.Dev);
            AddIf(UseQA, suite.QA);
            AddIf(UseUT, suite.UT);
            AddIf(UseProd, suite.Prod);
        }

        foreach (var suite in UsedToolSuites)
        {
            // Local files
            AddIf(UseFolder, suite.Folder, fileLinks);
            AddIf(UseSln, suite.Solution, fileLinks);

            // Dev Ops
            AddIf(UseRepo, suite.DevOps.Repo);
            AddIf(UseCommits, suite.DevOps.Commits);
            AddIf(UsePushes, suite.DevOps.Pushes);
            AddIf(UseBranches, suite.DevOps.Branches);
            AddIf(UseTags, suite.DevOps.Tags);
            AddIf(UsePullRequests, suite.DevOps.PullRequests);

            if (UsePipelines && suite.DevOps.Pipelines != null)
            {
                AddIf(UseDev, suite.DevOps.Pipelines.Dev_Gated);
                AddIf(UseQA, suite.DevOps.Pipelines.QA_CI);
                AddIf(UseUT || UseProd, suite.DevOps.Pipelines.UT_Prod_Release);
            }

            if (UseReleases && suite.DevOps.Releases != null)
            {
                AddIf(UseDev, suite.DevOps.Releases.Dev);
                AddIf(UseQA, suite.DevOps.Releases.QA);
                AddIf(UseUT || UseProd, suite.DevOps.Releases.UT_Prod);
            }

            // Registered cloud computing services, etc.
            // Ex: ["AppInsights", "KeyVault", ...]
            foreach ((string key, PortalStringSuite val) in suite.Links)
                AddPortalStringSuiteIf(IsLinkUsed(key), val);
        }

        return (fileLinks.ToList(), webLinks.ToList());
    }
}
