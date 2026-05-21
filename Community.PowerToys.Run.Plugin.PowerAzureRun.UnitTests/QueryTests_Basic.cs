using Community.PowerToys.Run.Plugin.PowerAzureRun.Classes;
using Community.PowerToys.Run.Plugin.PowerAzureRun.UnitTests.Constants;

namespace Community.PowerToys.Run.Plugin.PowerAzureRun.UnitTests;

[TestClass]
public class QueryTests_Basic
{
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

    [TestMethod]
    public void TestTop100()
    {
        var a = AutoCompleteHelper_Top100.Complete("a").ToList();
        Assert.IsTrue(a.Count == AutoCompleteHelper.MaxResults);
        Assert.IsTrue(a[0] == "a");
        CollectionAssert.AreEqual(
            new List<string>
            {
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
            }, a);



        var th = AutoCompleteHelper_Top100.Complete("th").ToList();
        Assert.IsTrue(th.Count == AutoCompleteHelper.MaxResults);
        CollectionAssert.AreEqual(
            new List<string>
            {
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
            }, th);

        Assert.IsFalse(th.Contains("this"), "Expected `th` to not contain \"this\", due to the returned results' max length of 10.");

        var asdf = AutoCompleteHelper_Top100.Complete("asdf").ToList();
        Assert.IsTrue(asdf.Count == 0);

        var e = AutoCompleteHelper_Top100.Complete("e").ToList();
        Assert.IsTrue(e.Count == AutoCompleteHelper.MaxResults);
        CollectionAssert.AreEqual(
            new List<string>
            {
                "even", // [0]

                "be", // [1]
                "because",
                "get",
                "he",
                "her",
                "me",
                "new",
                "people",
                "see"
            }, e);



        var ee = AutoCompleteHelper_Top100.Complete("e", 34).ToList();
        Assert.IsTrue(ee.Count == 34); // One shy of all 35 - test limiting
        CollectionAssert.AreEqual(
            new List<string>
            {
                "even", // [0]

                "be", // [1]
                "because",
                "get",
                "he",
                "her",
                "me",
                "new",
                "people",
                "see",
                "we",
                "well",
                "year",

                "one", // [2]
                "over",
                "she",
                "the",
                "their",
                "them",
                "then",
                "there",
                "these",
                "they",
                "use",
                "when",

                "after", // [3]
                "come",
                "give",
                "have",
                "like",
                "make",
                "other",
                "some",
                "take"
            }, ee);
    }

    [TestMethod]
    public void TestMaxLength()
    {
        var aaautocomplete = new AutoCompleteHelper(Enumerable.Range((int)'a', 'z' - 'a').Select(x => $"a{(char)x}"));
        Assert.IsTrue(aaautocomplete.Complete("a").Count() == AutoCompleteHelper.MaxResults);
        Assert.IsTrue(aaautocomplete.Complete("a", int.MaxValue).Count() == aaautocomplete.Count);
        Assert.IsTrue(aaautocomplete.Complete("a", 1).Count() == 1);
        Assert.IsTrue(aaautocomplete.Complete("a", 21).Count() == 21);
    }
}
