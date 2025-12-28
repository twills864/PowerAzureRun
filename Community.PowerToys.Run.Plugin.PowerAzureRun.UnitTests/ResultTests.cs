using Community.PowerToys.Run.Plugin.PowerAzureRun.Classes;

namespace Community.PowerToys.Run.Plugin.PowerAzureRun.UnitTests;

[TestClass]
public class ResultTests
{
    [ClassInitialize]
    public static void ClassInit(TestContext testContext)
    {
        // This method is called once for the test class, before any tests of the class are run.

        var plugin = new ParPlugin(); // Initialize ParPlugin.Instance
    }

    [TestMethod]
    public void FillBoilerplate_SetsExpectedProperties()
    {
        var result = new Result().FillBoilerplate();
        Assert.AreEqual(ParPlugin.Instance.IconPath, result.IcoPath);
        Assert.IsInstanceOfType<ParContextData>(result.ContextData);
    }

    [TestMethod]
    public void TestMultiHighlight()
    {
        var multi = new Result
        {
            Title = $"ABCDEFGHIJKLMNOPQRSTUVWXYZ",
            SubTitle = "___DEF___JKL___PQR___VWX__",
        }.FillBoilerplate();

        Assert.IsNull(multi.TitleHighlightData);

        string[] toHighlight = ["DEF", "JKL", "PQR", "VWX", "not in :)"];
        multi.HighlightTitle_First(toHighlight);

        Assert.IsNotNull(multi.TitleHighlightData);

        var check = toHighlight.SkipLast(1);
        foreach (var highlight in check)
        {
            foreach (char c in highlight)
            {
                int index = multi.Title.IndexOf(c);
                Assert.IsTrue(multi.TitleHighlightData.Contains(index), $"Expected character '{c}' at index {index} to be highlighted.");
            }
        }

        foreach (char c in toHighlight.Last())
        {
            int index = multi.Title.IndexOf(c);
            Assert.IsTrue(index == -1);
            Assert.IsFalse(multi.TitleHighlightData.Contains(index));
        }
    }

    [TestMethod]
    public void TestSingleHighlight()
    {
        var singles = new Result
        {
            Title = $"ABCDEFGHIJKLMNOPQRSTUVWXYZ",
            SubTitle = "ABC___GHI___MNO___STU__YZ",
        }.FillBoilerplate();

        Assert.IsNull(singles.TitleHighlightData);

        string[] toHighlight = ["ABC", "GHI", "MNO", "STU", "YZ", "not in :)"];
        foreach (string highlight in toHighlight)
            singles.HighlightTitle_First(highlight);

        Assert.IsNotNull(singles.TitleHighlightData);

        var check = toHighlight.SkipLast(1);
        foreach (var highlight in check)
        {
            foreach (char c in highlight)
            {
                int index = singles.Title.IndexOf(c);
                Assert.IsTrue(singles.TitleHighlightData.Contains(index), $"Expected character '{c}' at index {index} to be highlighted.");
            }
        }

        foreach (char c in toHighlight.Last())
        {
            int index = singles.Title.IndexOf(c);
            Assert.IsTrue(index == -1);
            Assert.IsFalse(singles.TitleHighlightData.Contains(index));
        }
    }

    [TestMethod]
    public void TestLastHighlight()
    {
        var single = new Result
        {
            Title = "AAAAA"
        }.FillBoilerplate().HighlightTitle_Last("A");

        Assert.IsNotNull(single.TitleHighlightData);
        Assert.AreEqual(single.TitleHighlightData.Count, 1);
        Assert.AreEqual(single.Title.LastIndexOf("A"), single.TitleHighlightData[0]);


        var multi = new Result
        {
            Title = "BBBBBCCCCC"
        }.FillBoilerplate().HighlightTitle_Last("B").HighlightTitle_Last("C");

        Assert.IsNotNull(multi.TitleHighlightData);
        Assert.AreEqual(2, multi.TitleHighlightData.Count);
        Assert.AreEqual(multi.Title.LastIndexOf("B"), multi.TitleHighlightData[0]);
        Assert.AreEqual(multi.Title.LastIndexOf("C"), multi.TitleHighlightData[1]);
    }
}
