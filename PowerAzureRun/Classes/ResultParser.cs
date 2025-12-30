using AzureSpreadsheetParser;
using AzureSpreadsheetParser.Models;
using AzureSpreadsheetParser.Spreadsheet;
using Community.PowerToys.Run.Plugin.PowerAzureRun.Extensions;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;

namespace Community.PowerToys.Run.Plugin.PowerAzureRun.Classes;

public class ResultParser
{
    public bool Dev { get; set; }
    public bool QA { get; set; }
    public bool UT { get; set; }
    public bool Prod { get; set; }

    public bool Folder { get; set; }
    public bool Sln { get; set; }

    public bool Repo { get; set; }
    public bool Commits { get; set; }
    public bool Pushes { get; set; }
    public bool Branches { get; set; }
    public bool Tags { get; set; }
    public bool PullRequests { get; set; }

    public bool KeyVault { get; set; }
    public bool AppInsights { get; set; }
    public bool Api { get; set; }
    public bool Web { get; set; }
    public bool Handlers { get; set; }
    public bool Fmp { get; set; }
    public bool Functions { get; set; }

    public bool SqlServer { get; set; }
    public bool SqlDatabase { get; set; }

    public bool Storage { get; set; }

    public List<ToolSuite> ToolSuites { get; set; } = [];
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



    public bool HasEnv => Dev || QA || UT || Prod;
    public bool HasTool => ToolSuites.Any();
    public bool HasAction => Folder || Sln || Repo || Commits || Pushes || Branches || Tags || PullRequests
        || KeyVault || AppInsights || Api || Web || Handlers || Fmp || Functions
        || SqlServer || SqlDatabase || Storage;

    public bool IsValid => HasEnv && HasTool && HasAction && ErrorMessages is null;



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
            if (term == "dev")
                parsed.Dev = true;
            else if (term == "qa")
                parsed.QA = true;
            else if (term == "ut")
                parsed.UT = true;
            else if (term == "prod")
                parsed.Prod = true;

            else if (term == "folder")
                parsed.Folder = true;
            else if (term == "sln")
                parsed.Sln = true;

            else if (term == "repo")
                parsed.Repo = true;
            else if (term == "commits")
                parsed.Commits = true;
            else if (term == "pushes")
                parsed.Pushes = true;
            else if (term == "branches")
                parsed.Branches = true;
            else if (term == "tags")
                parsed.Tags = true;
            else if (term == "pullrequests")
                parsed.PullRequests = true;

            else if (term == "keyvault")
                parsed.KeyVault = true;
            else if (term == "appinsights")
                parsed.AppInsights = true;
            else if (term == "api")
                parsed.Api = true;
            else if (term == "web")
                parsed.Web = true;
            else if (term == "handlers")
                parsed.Handlers = true;
            else if (term == "fmp")
                parsed.Fmp = true;
            else if (term == "functions")
                parsed.Functions = true;

            else if (term == "sqlserver")
                parsed.SqlServer = true;
            else if (term == "sqldatabase")
                parsed.SqlDatabase = true;

            else if (term == "storage")
                parsed.Storage = true;

            else if (TryGetToolsuite(term, out ToolSuite? toolSuite))
                parsed.ToolSuites.Add(toolSuite!);

            else
            {
                parsed.ErrorMessages ??= new();
                parsed.ErrorMessages.Add($"Unknown term {term}");
            }
        }

        return parsed.IsValid;
    }


    public async Task OpenLinksAsync()
    {
        (List<string> fileLinks, List<string> webLinks) = GetLinksToOpen();
        if (!fileLinks.Any() && !webLinks.Any())
        {
            MessageBox.Show("No links found.", "PowerAzureRun Error", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        string joined = string.Join("\r\n\r\n", fileLinks.Concat(webLinks));
        Clipboard.SetText(joined);
        if (MessageBox.Show(joined, "[DEBUG] Opening:", MessageBoxButton.OKCancel, MessageBoxImage.Question, MessageBoxResult.OK) == MessageBoxResult.Cancel)
            return;

        await OpenFileLinks();
        await OpenWebLinks();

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
                    ex.ShowMessageBox();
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
                        await Task.Delay(Configuration.SlnDelayMs);
                }
                catch (Exception ex)
                {
                    ex.ShowMessageBox();
                }
            }
        }

        async Task OpenWebLinks()
        {
            if (Configuration.UrlDelayMs == 0)
            {
                var args = new StringBuilder("--new-window ");

                foreach (var link in webLinks)
                    args.Append('"').Append(TransformLink(link)).Append("\" ");

                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = Configuration.ChromePath,
                        Arguments = args.ToString(),
                        UseShellExecute = false
                    });
                }
                catch (Exception ex)
                {
                    ex.ShowMessageBox();
                }
            }
            else
            {
                string newWindow = "--new-window ";

                for (int i = 0; i < webLinks.Count; i++)
                {
                    string? link = webLinks[i];
                    if (!Uri.IsWellFormedUriString(link, UriKind.Absolute))
                        continue;

                    Process.Start(new ProcessStartInfo
                    {
                        FileName = Configuration.ChromePath,
                        Arguments = $"{newWindow}{TransformLink(link)}",
                        UseShellExecute = true
                    });
                    newWindow = "";

                    if (i != (webLinks.Count - 1))
                        await Task.Delay(Configuration.UrlDelayMs);
                }
            }

            static string TransformLink(string link)
            {
#if !DEBUG
                return link;
#else
                string html = $"""
<!doctype html>
<html>
    <head><meta charset="utf-8"><title>{new PortalString(link).ResourceName}</title></head>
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

        List<Func<PortalSuite, PortalEnvironmentSuite?>> envFuncs = [];

        if (Dev)
            envFuncs.Add(p => p.Dev);
        if (QA)
            envFuncs.Add(p => p.QA);
        if (UT)
            envFuncs.Add(p => p.UT);
        if (Prod)
            envFuncs.Add(p => p.Prod);

        void Add(string? link, List<string>? links)
        {
            if (string.IsNullOrWhiteSpace(link))
                return;

            links ??= webLinks;
            links.Add(link);
        }
        void AddIf(bool test, string? link, List<string>? links = null)
        {
            if (!test)
                return;

            Add(link, links);
        }
        void AddUniqueIf(bool test, string? link, List<string>? links = null)
        {
            if (!test)
                return;

            links ??= webLinks;

            if (links.Contains(link!))
                return;

            Add(link, links);
        }

        foreach (var envFunc in envFuncs)
        {
            foreach (var suite in ToolSuites)
            {
                PortalEnvironmentSuite env = envFunc(suite.Portal)!;
                if (env is null)
                    continue;


                AddUniqueIf(Folder, suite.Folder, fileLinks);
                AddUniqueIf(Sln, suite.Solution, fileLinks);
                AddUniqueIf(Repo, suite.DevOps.Repo);
                AddUniqueIf(Commits, suite.DevOps.Commits);
                AddUniqueIf(Pushes, suite.DevOps.Pushes);
                AddUniqueIf(Branches, suite.DevOps.Branches);
                AddUniqueIf(Tags, suite.DevOps.Tags);
                AddUniqueIf(PullRequests, suite.DevOps.PullRequests);

                AddIf(KeyVault, env.KeyVault);
                AddIf(AppInsights, env.AppInsights);
                AddIf(Api, env.Apps.Api);
                AddIf(Web, env.Apps.Web);
                AddIf(Handlers, env.Apps.Handlers);
                AddIf(Fmp, env.Apps.FailedMessageHandlers);
                AddIf(Functions, env.Apps.Functions);
                AddIf(SqlServer, env.SqlServer);
                AddIf(SqlDatabase, env.SqlDatabase);
                AddIf(Storage, env.Storage);
            }
        }

        return (fileLinks, webLinks);
    }

    private static bool TryGetToolsuite(string parsedToolName, out ToolSuite? toolSuite)
    {
        toolSuite = AzureSpreadsheet.Instance.ToolSuites.Where(x => x.ToolNameSearch == parsedToolName).FirstOrDefault();
        return toolSuite != default;
    }
}
