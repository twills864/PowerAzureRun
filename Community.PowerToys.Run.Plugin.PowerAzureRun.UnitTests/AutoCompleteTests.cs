using Community.PowerToys.Run.Plugin.PowerAzureRun.Classes;
using Newtonsoft.Json;
using PowerAzureRun.Shared.Extensions;
using PowerAzureRun.Shared.Util;
using System.Diagnostics;
using Wox.Plugin;

namespace Community.PowerToys.Run.Plugin.PowerAzureRun.UnitTests;

[TestClass]
public class AutoCompleteTests
{
    internal static readonly AutoCompleteHelper Autocomplete = new AutoCompleteHelper([
        #region "dev", ...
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

        "keyvault",
        "appinsights",
        "api",
        "apim",
        "web",
        "url",
        "functions",

        "sqlServer",
        "sqlDatabase",

        "storage",

        //.. tools.Select(x => x.ToolName.Replace(" ", "")),
        "BackScratcher",
        "HackerHacker",
        "CatRemover",
        "ShakeZuler",
        "MicRuler",
        "OldSchooler"
        #endregion // "dev", ...
    ]);

    [ClassInitialize]
    public static void ClassInit(TestContext testContext)
    {
        // This method is called once for the test class, before any tests of the class are run.
    }

    [TestInitialize]
    public void TestInit()
    {
        // This method is called before each test method.
    }

    [TestMethod]
    public void TestExtensions()
    {
        var test5 = new Query("test1 test2 test3 test4 test5");
        Assert.AreEqual("test5", test5.LastTerm());

        (string[] previousTerms, string lastTerm) = test5.SplitLastTerm();
        CollectionAssert.AreEqual(new string[] { "test1", "test2", "test3", "test4" }, previousTerms);
        Assert.AreEqual("test5", lastTerm);

        var test0 = new Query("");
        Assert.AreEqual("", test0.LastTerm());

        (previousTerms, lastTerm) = test0.SplitLastTerm();
        CollectionAssert.AreEqual(Array.Empty<string>(), previousTerms);
        Assert.AreEqual("", lastTerm);

        var title = new Query("test1 test2 test3 test4 t");
        Assert.AreEqual("test1 test2 test3 test4 test5", title.ToTitle("test5"));
    }

    [StackTraceHidden]
    private void AssertQueryReturns(string queryText, string[] expectedCompletions)
    {
        var results = Autocomplete.Complete(queryText).ToArray();

        try
        {
            Assert.IsTrue(results.Length <= AutoCompleteHelper.MaxResults);
            Assert.IsTrue(expectedCompletions.Length <= AutoCompleteHelper.MaxResults);
            CollectionAssert.AreEqual(expectedCompletions, results);
        }
        catch (AssertFailedException)
        {
            if (Debugger.IsAttached)
                StringUtil.SetClipboard(JsonConvert.SerializeObject(results, Formatting.None));
            throw;
        }
    }


    [TestMethod]
    public void TestComplete_Basic() // Sort order: Earliest position of search, then alphabetical from there.
    {
        AssertQueryReturns("a", ["api", "apim", "appinsights", "BackScratcher", "CatRemover", "HackerHacker", "qa", "tags", "branches", "ShakeZuler"]);

        AssertQueryReturns("b", ["BackScratcher", "branches", "web", "sqlDatabase"]);

        AssertQueryReturns("c", ["CatRemover", "commits", "BackScratcher", "HackerHacker", "MicRuler", "functions", "branches", "OldSchooler"]);

        AssertQueryReturns("d", ["dev", "OldSchooler", "folder", "prod", "sqlDatabase"]);
        AssertQueryReturns("de", ["dev", "folder"]);
        AssertQueryReturns("dev", ["dev"]);

        AssertQueryReturns("f", ["folder", "functions"]);

        AssertQueryReturns("h", ["HackerHacker", "ShakeZuler", "pushes", "branches", "OldSchooler", "appinsights", "BackScratcher"]);

        AssertQueryReturns("k", ["keyvault", "BackScratcher", "HackerHacker", "ShakeZuler"]);

        AssertQueryReturns("m", ["MicRuler", "commits", "apim", "CatRemover"]);

        AssertQueryReturns("o", ["OldSchooler", "commits", "folder", "prod", "storage", "repo", "CatRemover", "functions"]);

        AssertQueryReturns("p", ["pipelines", "prod", "pullrequests", "pushes", "api", "apim", "appinsights", "repo"]);
        AssertQueryReturns("pu", ["pullrequests", "pushes"]);

        AssertQueryReturns("q", ["qa", "sqlDatabase", "sqlServer", "pullrequests"]);

        AssertQueryReturns("r", ["releases", "repo", "branches", "prod", "url", "CatRemover", "MicRuler", "storage", "pullrequests", "folder"]);

        AssertQueryReturns("s", ["ShakeZuler", "sln", "sqlDatabase", "sqlServer", "storage", "pushes", "OldSchooler", "tags", "BackScratcher", "appinsights"]);
        AssertQueryReturns("sl", ["sln"]);
        AssertQueryReturns("sq", ["sqlDatabase", "sqlServer"]);

        AssertQueryReturns("t", ["tags", "storage", "ut", "CatRemover", "functions", "commits", "sqlDatabase", "keyvault", "BackScratcher", "appinsights"]);

        AssertQueryReturns("u", ["url", "ut", "functions", "pullrequests", "pushes", "MicRuler", "keyvault", "ShakeZuler"]);

        AssertQueryReturns("w", ["web"]);
    }


    [TestMethod]
    public void TestComplete_Multiple()
    {
        AssertQueryReturns("dev keyvault backscrat", ["BackScratcher"]);

        AssertQueryReturns("dev b", ["BackScratcher", "branches", "web", "sqlDatabase"]);
        AssertQueryReturns("dev backscratcher b", ["branches", "web", "sqlDatabase"]);
        AssertQueryReturns("dev backscratcher branches b", ["web", "sqlDatabase"]);
        AssertQueryReturns("dev backscratcher branches web b", ["sqlDatabase"]);
        AssertQueryReturns("dev backscratcher branches web sqlDatabase b", []);
    }
}
