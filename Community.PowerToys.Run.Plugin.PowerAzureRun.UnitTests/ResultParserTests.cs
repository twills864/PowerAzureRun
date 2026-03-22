using AzureConfigParser;
using AzureConfigParser.Models;
using Community.PowerToys.Run.Plugin.PowerAzureRun.Classes;
using PowerAzureRun.Shared.Util;
using System.Diagnostics;

namespace Community.PowerToys.Run.Plugin.PowerAzureRun.UnitTests;

[TestClass]
public class ResultParserTests
{
    [ClassInitialize]
    public static void ClassInit(TestContext testContext)
    {
        // This method is called once for the test class, before any tests of the class are run.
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


    //[StackTraceHidden]
    private void AssertLinksToOpen(IEnumerable<string> fileLinks, IEnumerable<string> webLinks, ResultParser parser)
    {
        (List<string> parsedFileLinks, List<string> parsedWebLinks) = parser.GetLinksToOpen();


        List<string> decoupledFileLinks = fileLinks.SelectMany(LinkCoupler.Decouple).Distinct().ToList();
        List<string> decoupledWebLinks = webLinks.SelectMany(LinkCoupler.Decouple).Distinct().ToList();

        CollectionAssert.AreEquivalent(decoupledFileLinks, parsedFileLinks);
        CollectionAssert.AreEquivalent(decoupledWebLinks, parsedWebLinks);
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
        Assert.IsTrue(goodBackStratch.UseDev);
        Assert.IsTrue(goodBackStratch.UseKeyVault);
        Assert.IsTrue(goodBackStratch.UsedToolSuites.Any(x => x.ToolName == "Back Scratcher"));


        var tool = AzureConfig.ToolSuites.Where(x => x.ToolName == "Back Scratcher").FirstOrDefault()!;
        Assert.IsNotNull(tool);

        AssertLinksToOpen([], [tool.Portal.KeyVault!.Dev!], goodBackStratch);
    }

    [TestMethod]
    public void TestBigParse()
    {
        bool found = TryParse("dev qa ut prod backscratcher catremover folder sln repo commits pushes branches tags pullrequests pipelines releases keyvault appinsights api apim web url handlers fmp functions sqlserver sqldatabase storage", out ResultParser parsed);
        Assert.IsTrue(found);
        Assert.IsTrue(parsed.HasEnv);
        Assert.IsTrue(parsed.HasTool);
        Assert.IsTrue(parsed.HasAction);
        Assert.IsTrue(parsed.IsValid);
        Assert.IsNull(parsed.ErrorMessage);

        Assert.IsTrue(parsed.UseDev);
        Assert.IsTrue(parsed.UseQA);
        Assert.IsTrue(parsed.UseUT);
        Assert.IsTrue(parsed.UseProd);

        Assert.IsTrue(parsed.UseFolder);
        Assert.IsTrue(parsed.UseSln);

        Assert.IsTrue(parsed.UseRepo);
        Assert.IsTrue(parsed.UseCommits);
        Assert.IsTrue(parsed.UsePushes);
        Assert.IsTrue(parsed.UseBranches);
        Assert.IsTrue(parsed.UseTags);
        Assert.IsTrue(parsed.UsePullRequests);

        Assert.IsTrue(parsed.UseKeyVault);
        Assert.IsTrue(parsed.UseAppInsights);
        Assert.IsTrue(parsed.UseApi);
        Assert.IsTrue(parsed.UseApim);
        Assert.IsTrue(parsed.UseWeb);
        Assert.IsTrue(parsed.UseUrl);
        Assert.IsTrue(parsed.UseHandlers);
        Assert.IsTrue(parsed.UseFmp);
        Assert.IsTrue(parsed.UseFunctions);

        Assert.IsTrue(parsed.UseSqlServer);
        Assert.IsTrue(parsed.UseSqlDatabase);

        Assert.IsTrue(parsed.UseStorage);

        CollectionAssert.AreEquivalent(parsed.UsedToolSuites.Select(x => x.ToolName).ToArray(), new string[] { "Back Scratcher", "Cat Remover" });

        var backScratcher = parsed.UsedToolSuites.Where(x => x.ToolName == "Back Scratcher").FirstOrDefault()!;
        var catRemover = parsed.UsedToolSuites.Where(x => x.ToolName == "Cat Remover").FirstOrDefault()!;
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

        foreach (var tool in tools)
        {
            webLinks.Add(tool.DevOps.Repo);
            webLinks.Add(tool.DevOps.Commits);
            webLinks.Add(tool.DevOps.Pushes);
            webLinks.Add(tool.DevOps.Branches);
            webLinks.Add(tool.DevOps.Tags);
            webLinks.Add(tool.DevOps.PullRequests);

            webLinks.AddRange(tool.DevOps.Pipelines!.AllEnvironmentStrings().Select(x => x!.Url)!);
            webLinks.AddRange(tool.DevOps.Releases!.AllEnvironmentStrings().Select(x => x!.Url)!);
        }


        foreach (var tool in tools)
        {
            webLinks.AddRange(tool.Portal.KeyVault!.AllEnvironmentStrings().Select(x => x!.Url)!);
            webLinks.AddRange(tool.Portal.AppInsights!.AllEnvironmentStrings().Select(x => x!.Url)!);
            webLinks.AddRange(tool.Portal.Apps.Api!.AllEnvironmentStrings().Select(x => x!.Url)!);
            webLinks.AddRange(tool.Portal.Apps.Apim!.AllEnvironmentStrings().Select(x => x!.Url)!);
            webLinks.AddRange(tool.Portal.Apps.Web!.AllEnvironmentStrings().Select(x => x!.Url)!);
            webLinks.AddRange(tool.Portal.Apps.Url!.AllEnvironmentStrings().Select(x => x!.Url)!);
            webLinks.AddRange(tool.Portal.Apps.Handlers!.AllEnvironmentStrings().Select(x => x!.Url)!);
            webLinks.AddRange(tool.Portal.Apps.FailedMessageHandlers!.AllEnvironmentStrings().Select(x => x!.Url)!);
            webLinks.AddRange(tool.Portal.Apps.Functions!.AllEnvironmentStrings().Select(x => x!.Url)!);
            webLinks.AddRange(tool.Portal.SqlServer!.AllEnvironmentStrings().Select(x => x!.Url)!);
            webLinks.AddRange(tool.Portal.SqlDatabase!.AllEnvironmentStrings().Select(x => x!.Url)!);
            webLinks.AddRange(tool.Portal.Storage!.AllEnvironmentStrings().Select(x => x!.Url)!);
        }

        AssertLinksToOpen(fileLinks, webLinks, parsed);
    }

    /// <summary>
    /// Instant legacy code. I'm sorry for writing this :(
    /// </summary>
    [TestMethod]
    public void ComprehensivelyTestParse()
    {
        var tools = AzureConfig.ToolSuites;

        (string search, Func<ResultParser, bool> prop, Func<ToolSuite, (IEnumerable<string> links, bool isFileLink)> link)[] searches = [
            ("folder", r => r.UseFolder, t => ([t.Folder], true)),
            ("sln", r => r.UseSln, t => ([t.Solution], true)),
            ("repo", r => r.UseRepo, t => ([t.DevOps.Repo], false)),
            ("commits", r => r.UseCommits, t => ([t.DevOps.Commits], false)),
            ("pushes", r => r.UsePushes, t => ([t.DevOps.Pushes], false)),
            ("branches", r => r.UseBranches, t => ([t.DevOps.Branches], false)),
            ("tags", r => r.UseTags, t => ([t.DevOps.Tags], false)),
            ("pullrequests", r => r.UsePullRequests, t => ([t.DevOps.PullRequests], false)),

            ("pipelines", r => r.UsePipelines, t => (t.DevOps.Pipelines!.AllUrls(), false)),
            ("releases", r => r.UseReleases, t => (t.DevOps.Releases!.AllUrls(), false)),

            ("keyvault", r => r.UseKeyVault, t => (t.Portal.KeyVault!.AllUrls(), false)),
            ("appinsights", r => r.UseAppInsights, t => (t.Portal.AppInsights!.AllUrls(), false)),
            ("api", r => r.UseApi, t => (t.Portal.Apps.Api!.AllUrls(), false)),
            ("apim", r => r.UseApim, t => (t.Portal.Apps.Apim!.AllUrls(), false)),
            ("web", r => r.UseWeb, t => (t.Portal.Apps.Web!.AllUrls(), false)),
            ("url", r => r.UseUrl, t => (t.Portal.Apps.Url!.AllUrls(), false)),
            ("handlers", r => r.UseHandlers, t => (t.Portal.Apps.Handlers!.AllUrls(), false)),
            ("fmp", r => r.UseFmp, t => (t.Portal.Apps.FailedMessageHandlers!.AllUrls(), false)),
            ("functions", r => r.UseFunctions, t => (t.Portal.Apps.Functions!.AllUrls(), false)),
            ("sqlserver", r => r.UseSqlServer, t => (t.Portal.SqlServer!.AllUrls(), false)),
            ("sqldatabase", r => r.UseSqlDatabase, t => (t.Portal.SqlDatabase!.AllUrls(), false)),
            ("storage", r => r.UseStorage, t => (t.Portal.Storage!.AllUrls(), false)),
        ];

        int tested = 0;

        foreach (ToolSuite tool in tools)
        {
            foreach (string envString in new string[] { "dev", "qa", "ut", "prod" })
            {
                foreach ((string search, Func<ResultParser, bool> prop, Func<ToolSuite, (IEnumerable<string> links, bool isFileLink)> linkFunc) in searches)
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
                        "dev" => parsed.UseDev,
                        "qa" => parsed.UseQA,
                        "ut" => parsed.UseUT,
                        "prod" => parsed.UseProd,
                        _ => false
                    }, $"Parsed result missing env flag for query: {query}");

                    var foundTool = parsed.UsedToolSuites.FirstOrDefault(x => x.ToolName == tool.ToolName);
                    Assert.IsNotNull(foundTool, $"Parsed result missing tool suite for query: {query}");

                    bool propTrue = prop(parsed);
                    Assert.IsTrue(propTrue, $"Parsed result missing action flag for query: {query}");


                    (IEnumerable<string> links, bool isFileLink) = linkFunc(tool);
                    string link = links.Count() == 1 ? links.Single() : envString switch
                    {
                        "dev" => links.ElementAt(0),
                        "qa" => links.ElementAt(1),
                        "ut" => links.ElementAt(2),
                        "prod" => links.Last(),
                        _ => throw new ArgumentException()
                    };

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