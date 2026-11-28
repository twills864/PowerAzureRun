using PowerAzureRun.AzureConfigParser;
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
        Assert.AreEqual("unittestsorg", AzureConfig.DevOpsRepoOrganizationName);
        Assert.AreEqual("UnitTestsOrg", AzureConfig.DevOpsRepoProjectName);
    }
}