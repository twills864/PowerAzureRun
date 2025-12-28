using Autypo;
using Autypo.Configuration;
using PowerAzureRun.Shared.Util;
using Wox.Plugin;

namespace Community.PowerToys.Run.Plugin.PowerAzureRun.UnitTests;

[TestClass]
public class QueryTests
{
    [ClassInitialize]
    public static void ClassInit(TestContext testContext)
    {
        // This method is called once for the test class, before any tests of the class are run.
        Plugin = new ParPlugin();
        AutypoComplete_Top100 = AsyncUtil.RunSynchronously(async () => await AutypoFactory.CreateCompleteAsync(config => config
           .WithDataSource(Top100MostCommonWordsAlphabetized)
           .WithEagerLoading()
           .WithIndex(s => s, index => index.AddMinimumLengthQueryFilter(1))
       ));
    }

    [TestInitialize]
    public void TestInit()
    {
        // This method is called before each test method.
    }

    [TestMethod]
    public void TestTop100()
    {
        var dev = Plugin.Query(new Query("dev"));
        Assert.IsTrue(dev.Count > 0);
    }

    internal static ParPlugin Plugin { get; private set; } = null!;

    internal static IAutypoComplete AutypoComplete_Top100 { get; private set; } = null!;

    internal static List<string> Top100MostCommonWordsAlphabetized = [
        #region "a", ...
        "a",
        "about",
        "after",
        "all",
        "also",
        "an",
        "and",
        "any",
        "as",
        "at",
        "back",
        "be",
        "because",
        "but",
        "by",
        "can",
        "come",
        "could",
        "day",
        "do",
        "even",
        "first",
        "for",
        "from",
        "get",
        "give",
        "go",
        "good",
        "have",
        "he",
        "her",
        "him",
        "his",
        "how",
        "I",
        "if",
        "in",
        "into",
        "it",
        "its",
        "just",
        "know",
        "like",
        "look",
        "make",
        "me",
        "most",
        "my",
        "new",
        "no",
        "not",
        "now",
        "of",
        "on",
        "one",
        "only",
        "or",
        "other",
        "our",
        "out",
        "over",
        "people",
        "say",
        "see",
        "she",
        "so",
        "some",
        "take",
        "than",
        "that",
        "the",
        "their",
        "them",
        "then",
        "there",
        "these",
        "they",
        "think",
        "this",
        "time",
        "to",
        "two",
        "up",
        "us",
        "use",
        "want",
        "way",
        "we",
        "well",
        "what",
        "when",
        "which",
        "who",
        "will",
        "with",
        "work",
        "would",
        "year",
        "you",
        "your",
    #endregion
    ];

}
