using Community.PowerToys.Run.Plugin.PowerAzureRun.Classes;
using PowerAzureRun.Shared.Extensions;
using System.Diagnostics;
using Wox.Plugin;

namespace Community.PowerToys.Run.Plugin.PowerAzureRun.UnitTests;

[TestClass]
public class AutoCompleteTests
{
    [ClassInitialize]
    public static void ClassInit(TestContext testContext)
    {
        // This method is called once for the test class, before any tests of the class are run.
        Autocomplete = new AutoCompleteHelper(GetAutucompleteSource());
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
    private void AssertQueryReturns(string queryText, params string[] expectedCompletions)
    {
        var query = new Query(queryText);
        var results = Autocomplete.Complete(query).ToArray();

        // AreEquivalent() because we don't necessarily care about order.
        CollectionAssert.AreEquivalent(expectedCompletions, results);
    }

    [TestMethod]
    public void TestComplete_Basic()
    {
        AssertQueryReturns("a", ["api", "apim", "appinsights"]);

        AssertQueryReturns("b", ["BackScratcher", "branches"]);

        AssertQueryReturns("c", ["CatRemover", "commits"]);

        AssertQueryReturns("d", ["dev"]);
        AssertQueryReturns("de", ["dev"]);
        AssertQueryReturns("dev", ["dev"]);

        AssertQueryReturns("f", ["fmp", "folder", "functions"]);

        AssertQueryReturns("h", ["HackerHacker", "handlers"]);
        AssertQueryReturns("ha", ["HackerHacker", "handlers"]);
        AssertQueryReturns("han", ["handlers"]);

        AssertQueryReturns("k", ["keyvault"]);

        AssertQueryReturns("m", ["MicRuler"]);

        AssertQueryReturns("o", ["OldSchooler"]);

        AssertQueryReturns("p", ["prod", "pipelines", "pullrequests", "pushes"]);
        AssertQueryReturns("pu", ["pullrequests", "pushes"]);

        AssertQueryReturns("q", ["qa"]);


        AssertQueryReturns("r", ["releases", "repo"]);


        AssertQueryReturns("s", ["ShakeZuler", "sln", "sqlDatabase", "sqlServer", "storage"]);
        AssertQueryReturns("sl", ["sln"]);
        AssertQueryReturns("sq", ["sqlDatabase", "sqlServer"]);

        AssertQueryReturns("t", ["tags"]);

        AssertQueryReturns("u", ["url", "ut"]);

        AssertQueryReturns("w", ["web"]);
    }


    [TestMethod]
    public void TestComplete_Multiple()
    {
        AssertQueryReturns("dev keyvault backscrat", ["BackScratcher"]);

        AssertQueryReturns("dev s", ["ShakeZuler", "sln", "sqlDatabase", "sqlServer", "storage"]);
        AssertQueryReturns("dev ShakeZuler s", ["sln", "sqlDatabase", "sqlServer", "storage"]);
        AssertQueryReturns("dev ShakeZuler sln s", ["sqlDatabase", "sqlServer", "storage"]);
        AssertQueryReturns("dev ShakeZuler sln sqlDatabase s", ["sqlServer", "storage"]);
        AssertQueryReturns("dev ShakeZuler sln sqlDatabase sqlServer s", ["storage"]);
        AssertQueryReturns("dev ShakeZuler sln sqlDatabase sqlServer storage s", []);
    }



    internal static AutoCompleteHelper Autocomplete { get; private set; } = null!;
    private static List<string> GetAutucompleteSource() // List<ToolSuite> tools
    {
        List<string> words =
        [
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
            "handlers",
            "fmp",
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
        ];

        return words;
    }

}
