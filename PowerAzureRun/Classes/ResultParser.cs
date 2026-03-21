using AzureConfigParser;
using AzureConfigParser.Models;
using AzureConfigParser.Models.StringSuites;
using PowerAzureRun.Shared.Extensions;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;

namespace Community.PowerToys.Run.Plugin.PowerAzureRun.Classes;

public class ResultParser
{
    public bool UsePluginReload { get; set; }
    public bool UsePluginConfig { get; set; }

    public bool UseDev { get; set; }
    public bool UseQA { get; set; }
    public bool UseUT { get; set; }
    public bool UseProd { get; set; }

    public bool UseFolder { get; set; }
    public bool UseSln { get; set; }

    public bool UseRepo { get; set; }
    public bool UseCommits { get; set; }
    public bool UsePushes { get; set; }
    public bool UseBranches { get; set; }
    public bool UseTags { get; set; }
    public bool UsePullRequests { get; set; }
    public bool UsePipelines { get; set; }
    public bool UseReleases { get; set; }

    public bool UseKeyVault { get; set; }
    public bool UseAppInsights { get; set; }
    public bool UseApi { get; set; }
    public bool UseApim { get; set; }
    public bool UseWeb { get; set; }
    public bool UseUrl { get; set; }
    public bool UseHandlers { get; set; }
    public bool UseFmp { get; set; }
    public bool UseFunctions { get; set; }

    public bool UseSqlServer { get; set; }
    public bool UseSqlDatabase { get; set; }

    public bool UseStorage { get; set; }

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



    public bool HasEnv => UseDev || UseQA || UseUT || UseProd;
    public bool HasTool => UsedToolSuites.Any();

    public bool HasStaticAction => UsePluginConfig || UsePluginReload;
    public bool HasLocalAction => UseFolder || UseSln;
    public bool HasDevOpsAction => UseRepo || UseCommits || UsePushes || UseBranches || UseTags || UsePullRequests || UsePipelines || UseReleases;
    public bool HasPortalAction => UseKeyVault || UseAppInsights || UseApi || UseApim || UseWeb || UseUrl || UseHandlers || UseFmp || UseFunctions
        || UseSqlServer || UseSqlDatabase || UseStorage;
    public bool HasAction => HasLocalAction || HasDevOpsAction || HasPortalAction;


    public bool NeedsEnv => HasPortalAction || UsePipelines || UseReleases;
    public bool IsValid => HasStaticAction ? true : HasTool && HasAction && ErrorMessages is null
        && (!NeedsEnv || HasEnv);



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
            if (term == "plugin_config")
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

            else if (term == "keyvault")
                parsed.UseKeyVault = true;
            else if (term == "appinsights")
                parsed.UseAppInsights = true;
            else if (term == "api")
                parsed.UseApi = true;
            else if (term == "apim")
                parsed.UseApim = true;
            else if (term == "web")
                parsed.UseWeb = true;
            else if (term == "url")
                parsed.UseUrl = true;
            else if (term == "handlers")
                parsed.UseHandlers = true;
            else if (term == "fmp")
                parsed.UseFmp = true;
            else if (term == "functions")
                parsed.UseFunctions = true;

            else if (term == "sqlserver")
                parsed.UseSqlServer = true;
            else if (term == "sqldatabase")
                parsed.UseSqlDatabase = true;

            else if (term == "storage")
                parsed.UseStorage = true;

            else if (TryGetToolsuite(term, out ToolSuite? toolSuite))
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

            if (MessageBox.Show(joined, "[DEBUG] Opening:", MessageBoxButton.OKCancel, MessageBoxImage.Question, MessageBoxResult.OK) == MessageBoxResult.Cancel)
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
            {
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = "explorer.exe",
                        Arguments = $"/select,\"{AzureConfig.LoadedConfigPath}\""
                    });
                }
                catch (Exception ex)
                {
                    ex.Show();
                }
            }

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
                // Display the link as text on an otherwise blank page.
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
    }

    public (List<string> fileLinks, List<string> webLinks) GetLinksToOpen()
    {
        var fileLinks = new List<string>();
        var webLinks = new List<string>();


        void _Add(string? link, List<string>? links)
        {
            if (string.IsNullOrWhiteSpace(link))
                return;

            (links ?? webLinks).Add(link);
        }

        void AddIf(bool test, string? link, List<string>? links = null)
        {
            if (!test)
                return;

            links ??= webLinks;

            if (links.Contains(link!))
                return;

            _Add(link, links);
        }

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
            AddIf(UseFolder, suite.Folder, fileLinks);
            AddIf(UseSln, suite.Solution, fileLinks);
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

            AddPortalStringSuiteIf(UseKeyVault, suite.Portal.KeyVault);
            AddPortalStringSuiteIf(UseAppInsights, suite.Portal.AppInsights);
            AddPortalStringSuiteIf(UseApi, suite.Portal.Apps.Api);
            AddPortalStringSuiteIf(UseApim, suite.Portal.Apps.Apim);
            AddPortalStringSuiteIf(UseWeb, suite.Portal.Apps.Web);
            AddPortalStringSuiteIf(UseUrl, suite.Portal.Apps.Url);
            AddPortalStringSuiteIf(UseHandlers, suite.Portal.Apps.Handlers);
            AddPortalStringSuiteIf(UseFmp, suite.Portal.Apps.FailedMessageHandlers);
            AddPortalStringSuiteIf(UseFunctions, suite.Portal.Apps.Functions);
            AddPortalStringSuiteIf(UseSqlServer, suite.Portal.SqlServer);
            AddPortalStringSuiteIf(UseSqlDatabase, suite.Portal.SqlDatabase);
            AddPortalStringSuiteIf(UseStorage, suite.Portal.Storage);
        }

        return (fileLinks, webLinks);
    }
}
