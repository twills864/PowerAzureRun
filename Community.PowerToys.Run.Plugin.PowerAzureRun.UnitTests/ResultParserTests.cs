using AzureSpreadsheetParser.Models;
using AzureSpreadsheetParser.Spreadsheet;
using Community.PowerToys.Run.Plugin.PowerAzureRun.Classes;
using System.Diagnostics;

namespace Community.PowerToys.Run.Plugin.PowerAzureRun.UnitTests;

[TestClass]
public class ResultParserTests
{
    [ClassInitialize]
    public static void ClassInit(TestContext testContext)
    {
        // This method is called once for the test class, before any tests of the class are run.

        ParPlugin.InitForTests();
    }

    [StackTraceHidden]
    private bool TryParse(string title, out ResultParser parsed)
    {
        return ResultParser.TryParseResult(new Result { Title = title }, out parsed);
    }

    [TestMethod]
    public void TestBadParse()
    {
        bool bs = TryParse("s", out ResultParser rs);
        Assert.IsFalse(bs);
        Assert.IsNotNull(rs.ErrorMessage);

        bool foundBadBackStratch = TryParse("dev keyvault backscrat", out ResultParser badBackStratch);
        Assert.IsFalse(foundBadBackStratch);
        Assert.IsTrue(badBackStratch.HasEnv);
        Assert.IsFalse(badBackStratch.HasTool);
        Assert.IsTrue(badBackStratch.HasAction);
        Assert.IsFalse(badBackStratch.IsValid);
        Assert.IsNotNull(badBackStratch.ErrorMessage);
        CollectionAssert.AreEqual(new string[] { "Unknown term backscrat" }, badBackStratch.ErrorMessages!);
    }


    [StackTraceHidden]
    private void AssertLinksToOpen(IEnumerable<string> fileLinks, IEnumerable<string> webLinks, ResultParser parser)
    {
        (List<string> parsedFileLinks, List<string> parsedWebLinks) = parser.GetLinksToOpen();

        CollectionAssert.AreEquivalent(fileLinks.ToList(), parsedFileLinks);
        CollectionAssert.AreEquivalent(webLinks.ToList(), parsedWebLinks);
    }

    [TestMethod]
    public void TestGoodParse()
    {
        bool foundGoodBackStratch = TryParse("dev keyvault backscratcher", out ResultParser goodBackStratch);
        Assert.IsTrue(foundGoodBackStratch);
        Assert.IsTrue(goodBackStratch.HasEnv);
        Assert.IsTrue(goodBackStratch.HasTool);
        Assert.IsTrue(goodBackStratch.HasAction);
        Assert.IsTrue(goodBackStratch.IsValid);
        Assert.IsNull(goodBackStratch.ErrorMessage);
        Assert.IsTrue(goodBackStratch.Dev);
        Assert.IsTrue(goodBackStratch.KeyVault);
        Assert.IsTrue(goodBackStratch.ToolSuites.Any(x => x.ToolName == "Back Scratcher"));


        var tool = AzureSpreadsheet.Instance.ToolSuites.Where(x => x.ToolName == "Back Scratcher").FirstOrDefault()!;
        Assert.IsNotNull(tool);

        AssertLinksToOpen([], [tool.Portal.Dev!.KeyVault!], goodBackStratch);
    }

    [TestMethod]
    public void TestBigParse()
    {
        bool found = TryParse("dev qa ut prod backscratcher catremover folder sln repo commits pushes branches tags pullrequests keyvault appinsights api web handlers fmp functions sqlserver sqldatabase storage", out ResultParser parsed);
        Assert.IsTrue(found);
        Assert.IsTrue(parsed.HasEnv);
        Assert.IsTrue(parsed.HasTool);
        Assert.IsTrue(parsed.HasAction);
        Assert.IsTrue(parsed.IsValid);
        Assert.IsNull(parsed.ErrorMessage);

        Assert.IsTrue(parsed.Dev);
        Assert.IsTrue(parsed.QA);
        Assert.IsTrue(parsed.UT);
        Assert.IsTrue(parsed.Prod);

        Assert.IsTrue(parsed.Folder);
        Assert.IsTrue(parsed.Sln);

        Assert.IsTrue(parsed.Repo);
        Assert.IsTrue(parsed.Commits);
        Assert.IsTrue(parsed.Pushes);
        Assert.IsTrue(parsed.Branches);
        Assert.IsTrue(parsed.Tags);
        Assert.IsTrue(parsed.PullRequests);

        Assert.IsTrue(parsed.KeyVault);
        Assert.IsTrue(parsed.AppInsights);
        Assert.IsTrue(parsed.Api);
        Assert.IsTrue(parsed.Web);
        Assert.IsTrue(parsed.Handlers);
        Assert.IsTrue(parsed.Fmp);
        Assert.IsTrue(parsed.Functions);

        Assert.IsTrue(parsed.SqlServer);
        Assert.IsTrue(parsed.SqlDatabase);

        Assert.IsTrue(parsed.Storage);

        CollectionAssert.AreEquivalent(parsed.ToolSuites.Select(x => x.ToolName).ToArray(), new string[] { "Back Scratcher", "Cat Remover" });

        var backScratcher = parsed.ToolSuites.Where(x => x.ToolName == "Back Scratcher").FirstOrDefault()!;
        var catRemover = parsed.ToolSuites.Where(x => x.ToolName == "Cat Remover").FirstOrDefault()!;
        var tools = new[] { backScratcher, catRemover };

        Assert.IsNotNull(backScratcher);
        Assert.IsNotNull(catRemover);

        List<string> fileLinks = [];

        foreach (var tool in tools)
        {
            fileLinks.Add(tool.Solution);
            fileLinks.Add(tool.Folder);
        };

        List<string> webLinks = [];

        var envFuncs = new List<Func<PortalSuite, PortalEnvironmentSuite?>>()
        {
            p => p.Dev,
            p => p.QA,
            p => p.UT,
            p => p.Prod
        };

        foreach (var tool in tools)
        {
            webLinks.Add(tool.DevOps.Repo);
            webLinks.Add(tool.DevOps.Commits);
            webLinks.Add(tool.DevOps.Pushes);
            webLinks.Add(tool.DevOps.Branches);
            webLinks.Add(tool.DevOps.Tags);
            webLinks.Add(tool.DevOps.PullRequests);
        }

        foreach (var envFunc in envFuncs)
        {
            foreach (var tool in tools)
            {
                var env = envFunc(tool.Portal);

                if (env is null)
                    continue;

                webLinks.Add(env.KeyVault!);
                webLinks.Add(env.AppInsights!);
                webLinks.Add(env.Apps.Api!);
                webLinks.Add(env.Apps.Web!);
                webLinks.Add(env.Apps.Handlers!);
                webLinks.Add(env.Apps.FailedMessageHandlers!);
                webLinks.Add(env.Apps.Functions!);
                webLinks.Add(env.SqlServer!);
                webLinks.Add(env.SqlDatabase!);
                webLinks.Add(env.Storage!);
            }
        }

        AssertLinksToOpen(fileLinks, webLinks, parsed);
    }

    /// <summary>
    /// Instant legacy code. I'm sorry for writing this :(
    /// </summary>
    [TestMethod]
    public void ComprehensivelyTestParse()
    {
        var tools = AzureSpreadsheet.Instance.ToolSuites;
        (string env, Func<ToolSuite, PortalEnvironmentSuite> envFunc)[] envs = [
            ("dev", t => t.Portal.Dev!),
            ("qa", t => t.Portal.QA!),
            ("ut", t => t.Portal.UT!),
            ("prod", t => t.Portal.Prod!),
        ];
        (string search, Func<ResultParser, bool> prop, Func<ToolSuite, PortalEnvironmentSuite, (string link, bool isFileLink)> link)[] searches = [
            ("folder", r => r.Folder, (t, e) => (t.Folder, true)),
            ("sln", r => r.Sln, (t, e) => (t.Solution, true)),
            ("repo", r => r.Repo, (t, e) => (t.DevOps.Repo, false)),
            ("commits", r => r.Commits, (t, e) => (t.DevOps.Commits, false)),
            ("pushes", r => r.Pushes, (t, e) => (t.DevOps.Pushes, false)),
            ("branches", r => r.Branches, (t, e) => (t.DevOps.Branches, false)),
            ("tags", r => r.Tags, (t, e) => (t.DevOps.Tags, false)),
            ("pullrequests", r => r.PullRequests, (t, e) => (t.DevOps.PullRequests, false)),
            ("keyvault", r => r.KeyVault, (t, e) => (e.KeyVault!, false)),
            ("appinsights", r => r.AppInsights, (t, e) => (e.AppInsights!, false)),
            ("api", r => r.Api, (t, e) => (e.Apps.Api!, false)),
            ("web", r => r.Web, (t, e) => (e.Apps.Web!, false)),
            ("handlers", r => r.Handlers, (t, e) => (e.Apps.Handlers!, false)),
            ("fmp", r => r.Fmp, (t, e) => (e.Apps.FailedMessageHandlers!, false)),
            ("functions", r => r.Functions, (t, e) => (e.Apps.Functions!, false)),
            ("sqlserver", r => r.SqlServer, (t, e) => (e.SqlServer!, false)),
            ("sqldatabase", r => r.SqlDatabase, (t, e) => (e.SqlDatabase!, false)),
            ("storage", r => r.Storage, (t, e) => (e.Storage!, false)),
        ];

        int tested = 0;

        foreach (ToolSuite tool in tools)
        {
            foreach ((string envString, Func<ToolSuite, PortalEnvironmentSuite> envFunc) in envs)
            {
                PortalEnvironmentSuite env = envFunc(tool);

                foreach ((string search, Func<ResultParser, bool> prop, Func<ToolSuite, PortalEnvironmentSuite, (string link, bool isFileLink)> linkFunc) in searches)
                {
                    string query = $"{envString} {tool.ToolName.Replace(" ", "")} {search}";
                    bool found = TryParse(query, out ResultParser parsed);
                    Assert.IsTrue(found, $"Failed to parse query: {query}");
                    Assert.IsTrue(parsed.HasEnv, $"Parsed result missing env for query: {query}");
                    Assert.IsTrue(parsed.HasTool, $"Parsed result missing tool for query: {query}");
                    Assert.IsTrue(parsed.HasAction, $"Parsed result missing action for query: {query}");
                    Assert.IsTrue(parsed.IsValid, $"Parsed result invalid for query: {query}");
                    Assert.IsNull(parsed.ErrorMessage, $"Parsed result has error message for query: {query}");
                    Assert.IsTrue(envString switch
                    {
                        "dev" => parsed.Dev,
                        "qa" => parsed.QA,
                        "ut" => parsed.UT,
                        "prod" => parsed.Prod,
                        _ => false
                    }, $"Parsed result missing env flag for query: {query}");

                    var foundTool = parsed.ToolSuites.FirstOrDefault(x => x.ToolName == tool.ToolName);
                    Assert.IsNotNull(foundTool, $"Parsed result missing tool suite for query: {query}");

                    bool propTrue = prop(parsed);
                    Assert.IsTrue(propTrue, $"Parsed result missing action flag for query: {query}");

                    (string link, bool isFileLink) = linkFunc(tool, env);
                    string[] files = isFileLink ? [link] : [];
                    string[] webs = isFileLink ? [] : [link];
                    AssertLinksToOpen(files, webs, parsed);

                    tested++;
                }
            }
        }

        Debug.WriteLine("Tested {0} links.", tested);
    }
}