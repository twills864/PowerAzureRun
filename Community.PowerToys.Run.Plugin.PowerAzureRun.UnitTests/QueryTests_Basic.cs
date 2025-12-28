using Autypo;
using Autypo.Configuration;
using PowerAzureRun.Shared.Util;

namespace Community.PowerToys.Run.Plugin.PowerAzureRun.UnitTests;

[TestClass]
public class QueryTests_Basic
{
    [ClassInitialize]
    public static void ClassInit(TestContext testContext)
    {
        // This method is called once for the test class, before any tests of the class are run.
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
        var a = AutypoComplete_Top100.Complete("a").ToList();
        Assert.IsTrue(a.Count == 10);
        Assert.IsTrue(a[0] == "a");
        Assert.IsTrue(a.Contains("about"));
        Assert.IsTrue(a.Contains("after"));
        Assert.IsTrue(a.Contains("all"));
        Assert.IsTrue(a.Contains("also"));
        Assert.IsTrue(a.Contains("an"));
        Assert.IsTrue(a.Contains("and"));
        Assert.IsTrue(a.Contains("any"));
        Assert.IsTrue(a.Contains("as"));
        Assert.IsTrue(a.Contains("at"));


        var th = AutypoComplete_Top100.Complete("th").ToList();
        Assert.IsTrue(th.Count == 10);
        Assert.IsTrue(th.Contains("than"));
        Assert.IsTrue(th.Contains("that"));
        Assert.IsTrue(th.Contains("the"));
        Assert.IsTrue(th.Contains("them"));
        Assert.IsTrue(th.Contains("then"));
        Assert.IsTrue(th.Contains("there"));
        Assert.IsTrue(th.Contains("these"));
        Assert.IsTrue(th.Contains("they"));
        Assert.IsTrue(th.Contains("think"));
        Assert.IsTrue(th.Contains("this"));

        Assert.IsFalse(th.Contains("their"), "Expected `th` to not contain \"their\", due to the returned results' max length of 10.");

        var asdf = AutypoComplete_Top100.Complete("asdf").ToList();
        Assert.IsTrue(asdf.Count == 0);

        var e = AutypoComplete_Top100.Complete("e").ToList();
        Assert.IsTrue(e.Count == 1);
        Assert.IsTrue(e[0] == "even");
    }

    [TestMethod]
    public void TestMaxLength()
    {
        var aaautocomplete = AsyncUtil.RunSynchronously(async () => await AutypoFactory.CreateCompleteAsync(config => config
           .WithDataSource(Enumerable.Range((int)'a', 'z' - 'a').Select(x => $"a{(char)x}"))
           .WithEagerLoading()
           .WithIndex(s => s, index => index.AddMinimumLengthQueryFilter(1))));

        var a = aaautocomplete.Complete("a").ToList();
        Assert.IsTrue(a.Count == 10);
    }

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
