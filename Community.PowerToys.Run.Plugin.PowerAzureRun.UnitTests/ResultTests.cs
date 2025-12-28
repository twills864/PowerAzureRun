using Community.PowerToys.Run.Plugin.PowerAzureRun.Classes;

namespace Community.PowerToys.Run.Plugin.PowerAzureRun.UnitTests;

[TestClass]
public class ResultTests
{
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
        multi.HighlightTitle(toHighlight);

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
            singles.HighlightTitle(highlight);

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
}
