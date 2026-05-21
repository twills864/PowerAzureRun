using Community.PowerToys.Run.Plugin.PowerAzureRun.Classes;
using Community.PowerToys.Run.Plugin.PowerAzureRun.UnitTests.Constants;

namespace Community.PowerToys.Run.Plugin.PowerAzureRun.UnitTests;

[TestClass]
public class QueryTests
{
    internal static ParPlugin Plugin => PowerAzureRunTests.Plugin;

    internal static readonly AutoCompleteHelper AutoCompleteHelper_Top100 = new AutoCompleteHelper(Words.Top100MostCommonWordsAlphabetized);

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
}
