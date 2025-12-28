using AzureSpreadsheetParser;
using AzureSpreadsheetParser.Spreadsheet;
using PowerAzureRun.Shared.Util;


namespace Community.PowerToys.Run.Plugin.PowerAzureRun.UnitTests;

#pragma warning disable VSSpell001 // Spell Check
[TestClass]
public sealed class ToolSuiteTests
{
    [ClassInitialize]
    public static void ClassInit(TestContext context)
    {
        // This method is called once for the test class, before any tests of the class are run.
    }

    [TestInitialize]
    public void TestInit()
    {
        // This method is called before each test method.
    }

    [TestMethod]
    public void TestSpreadsheetParsing()
    {
        var sheet = AzureSpreadsheet.Instance;
        Assert.IsNotNull(sheet);

        var suites = sheet.ToToolSuites();
        Assert.IsNotNull(suites);

        Assert.IsTrue(suites.Count == 6);
        Assert.IsTrue(suites.Any(x => x.ToolName == "Back Scratcher"));
        Assert.IsTrue(suites.Any(x => x.ToolName == "Hacker Hacker"));
        Assert.IsTrue(suites.Any(x => x.ToolName == "Cat Remover"));
        Assert.IsTrue(suites.Any(x => x.ToolName == "Shake Zuler"));
        Assert.IsTrue(suites.Any(x => x.ToolName == "Mic Ruler"));
        Assert.IsTrue(suites.Any(x => x.ToolName == "Old Schooler"));

        var tool = suites.Where(x => x.ToolName == "Back Scratcher").First();
        Assert.AreEqual(@"C:/Users/me/source/repos/BackScratcher/MyOrg.BackScratcher", tool.Folder);
        Assert.AreEqual(@"C:/Users/me/source/repos/BackScratcher/MyOrg.BackScratcher/BackScratcher.sln", tool.Solution);
        Assert.AreEqual(@"BackScratcher", tool.DevOps.RepoName);
        Assert.AreEqual(@"https://dev.azure.com/myorganization/MyProject/_release?_a=releases&view=mine&definitionId=17", tool.DevOps.Pipeline);
        Assert.AreEqual(@"https://dev.azure.com/myorganization/MyProject/_release?_a=releases&view=mine&definitionId=36", tool.DevOps.Release);
        Assert.AreEqual(@"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-BackScratcher/providers/Microsoft.KeyVault/vaults/dev-myorg-backscratcher-kv/secrets", (string?)tool.Portal.Dev!.KeyVault);
        Assert.AreEqual(@"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-BackScratcher/providers/Microsoft.Insights/components/dev-myorg-backscratcher-applicationinsights/overview", (string?)tool.Portal.Dev.AppInsights);
        Assert.AreEqual(@"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-BackScratcher/providers/Microsoft.Web/sites/dev-myorg-backscratcher-api/appServices", (string?)tool.Portal.Dev.Apps.Api);
        Assert.AreEqual(@"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-BackScratcher/providers/Microsoft.Web/sites/dev-myorg-backscratcher-web/appServices", (string?)tool.Portal.Dev.Apps.Web);
        Assert.AreEqual(@"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-BackScratcher/providers/Microsoft.Web/sites/dev-myorg-backscratcher-handlers/appServices", (string?)tool.Portal.Dev.Apps.Handlers);
        Assert.AreEqual(@"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-BackScratcher/providers/Microsoft.Web/sites/dev-myorg-backscratcher-fmp/appServices", (string?)tool.Portal.Dev.Apps.FailedMessageHandlers);
        Assert.AreEqual(@"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-BackScratcher/providers/Microsoft.Web/sites/dev-myorg-backscratcher-functions/appServices", (string?)tool.Portal.Dev.Apps.Functions);
        Assert.AreEqual(@"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-BackScratcher/providers/Microsoft.Sql/servers/devmyorgbackscratchersql/overview", (string?)tool.Portal.Dev.SqlServer);
        Assert.AreEqual(@"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-BackScratcher/providers/Microsoft.Sql/servers/devmyorgbackscratchersql/databases/DevMyOrgBackScratcherSQL/overview", (string?)tool.Portal.Dev.SqlDatabase);
        Assert.AreEqual(@"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-BackScratcher/providers/Microsoft.Storage/storageAccounts/devmyorgbackscratcherstorage/containersList", (string?)tool.Portal.Dev.Storage);


        var row = sheet.Dev.Rows.Where(x => x.Tool == "Back Scratcher").First();
        Assert.AreEqual(row.Tool, tool.ToolName);
        Assert.AreEqual(row.Folder, tool.Folder);
        Assert.AreEqual(row.Solution, tool.Solution);
        Assert.AreEqual(row.DevOpsRepoName, tool.DevOps.RepoName);
        Assert.AreEqual(row.Pipeline, tool.DevOps.Pipeline);
        Assert.AreEqual(row.Release, tool.DevOps.Release);
        Assert.AreEqual(row.KeyVault, (string?)tool.Portal.Dev.KeyVault);
        Assert.AreEqual(row.AppInsights, (string?)tool.Portal.Dev.AppInsights);
        Assert.AreEqual(row.ApiAppService, (string?)tool.Portal.Dev.Apps.Api);
        Assert.AreEqual(row.WebAppService, (string?)tool.Portal.Dev.Apps.Web);
        Assert.AreEqual(row.HandlersAppService, (string?)tool.Portal.Dev.Apps.Handlers);
        Assert.AreEqual(row.FailedMessageHandlersAppService, (string?)tool.Portal.Dev.Apps.FailedMessageHandlers);
        Assert.AreEqual(row.FunctionApp, (string?)tool.Portal.Dev.Apps.Functions);
        Assert.AreEqual(row.SqlServer, (string?)tool.Portal.Dev.SqlServer);
        Assert.AreEqual(row.SqlDatabase, (string?)tool.Portal.Dev.SqlDatabase);
        Assert.AreEqual(row.Storage, (string?)tool.Portal.Dev.Storage);

    }

    [TestMethod]
    public void TestSubstrings()
    {
        const string Base = "ABC:DEF:GHI";

        Assert.AreEqual("ABC", Base.SubstringBefore(":"));
        Assert.AreEqual("ABC:DEF", Base.SubstringBeforeLast(":"));
        Assert.AreEqual(4, Base.IndexAfter(":"));
        Assert.AreEqual(8, Base.IndexAfterLast(":"));
        Assert.AreEqual("DEF:GHI", Base.SubstringAfter(":"));
        Assert.AreEqual("GHI", Base.SubstringAfterLast(":"));
        Assert.AreEqual("DEF", Base.SubstringBetween(":", ":"));
        Assert.AreEqual(Base, Base.SubstringBetween("Asdfasdfasd", "asdfasdfsadf"));

        Assert.AreEqual("File.txt", "path/To/File.txt".SubstringAfterLast("/", StringComparison.OrdinalIgnoreCase));
        Assert.AreEqual("WORLD", "Hello[WORLD]Bye".SubstringBetween("[", "]", StringComparison.OrdinalIgnoreCase));
    }

    [TestMethod]
    public void TestConfig()
    {
        Assert.AreEqual("myorganization", Configuration.RepoOrganizationName);
        Assert.AreEqual("MyProject", Configuration.RepoProjectName);
    }
}