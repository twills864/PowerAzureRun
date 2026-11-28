using PowerAzureRun.Shared.Util;

namespace Community.PowerToys.Run.Plugin.PowerAzureRun.UnitTests;

[TestClass]
public sealed class LinkCouplerTests
{
    private const char S = LinkCoupler.DecoupleSeparator;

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

    #region Shamelessly written by AI
    [TestMethod]
    public void Couple_SingleUrl_ReturnsUrlWithoutSeparator()
    {
        string result = LinkCoupler.Couple(["https://example.com"]);
        Assert.AreEqual("https://example.com", result);
    }
    [TestMethod]
    public void Couple_MultipleUrls_ReturnsJoinedWithSeparator()
    {
        string result = LinkCoupler.Couple(["https://foo.com", "https://bar.com", "https://foobar.com"]);
        Assert.AreEqual($"https://foo.com{S}https://bar.com{S}https://foobar.com", result);
    }
    [TestMethod]
    public void Couple_EmptyEnumerable_ReturnsEmptyString()
    {
        string result = LinkCoupler.Couple([]);
        Assert.AreEqual(string.Empty, result);
    }
    [TestMethod]
    public void Couple_NullEntries_SkipsNulls()
    {
        string result = LinkCoupler.Couple(["https://foo.com", null, "https://bar.com"]);
        Assert.AreEqual($"https://foo.com{S}https://bar.com", result);
    }
    [TestMethod]
    public void Couple_WhitespaceEntries_SkipsWhitespace()
    {
        string result = LinkCoupler.Couple(["https://foo.com", "   ", "https://bar.com"]);
        Assert.AreEqual($"https://foo.com{S}https://bar.com", result);
    }
    [TestMethod]
    public void Couple_AllNullOrWhitespace_ReturnsEmptyString()
    {
        string result = LinkCoupler.Couple([null, "   ", ""]);
        Assert.AreEqual(string.Empty, result);
    }



    [TestMethod]
    public void Decouple_SingleUrl_ReturnsSingleElementArray()
    {
        string[] result = LinkCoupler.Decouple("https://example.com");
        CollectionAssert.AreEqual(new[] { "https://example.com" }, result);
    }
    [TestMethod]
    public void Decouple_CoupledUrls_ReturnsSplitArray()
    {
        string[] result = LinkCoupler.Decouple($"https://foo.com{S}https://bar.com{S}https://foobar.com");
        CollectionAssert.AreEqual(new[] { "https://foo.com", "https://bar.com", "https://foobar.com" }, result);
    }
    [TestMethod]
    public void Decouple_TrailingSeparator_IgnoresEmptyEntry()
    {
        string[] result = LinkCoupler.Decouple($"https://foo.com{S}");
        CollectionAssert.AreEqual(new[] { "https://foo.com" }, result);
    }
    [TestMethod]
    public void Decouple_LeadingSeparator_IgnoresEmptyEntry()
    {
        string[] result = LinkCoupler.Decouple($"{S}https://foo.com");
        CollectionAssert.AreEqual(new[] { "https://foo.com" }, result);
    }
    [TestMethod]
    public void Decouple_MiddleSeparator_IgnoresEmptyEntries()
    {
        string[] result = LinkCoupler.Decouple($"https://foo.com{S}{S}{S}{S}{S}https://bar.com");
        CollectionAssert.AreEqual(new[] { "https://foo.com", "https://bar.com" }, result);
    }



    [TestMethod]
    public void IsCoupled_CoupledString_ReturnsTrue()
    {
        bool result = LinkCoupler.IsCoupled($"https://foo.com{S}https://bar.com");
        Assert.IsTrue(result);
    }
    [TestMethod]
    public void IsCoupled_SingleUrl_ReturnsFalse()
    {
        bool result = LinkCoupler.IsCoupled("https://foo.com");
        Assert.IsFalse(result);
    }
    [TestMethod]
    public void IsCoupled_NullString_ReturnsFalse()
    {
        bool result = LinkCoupler.IsCoupled(null!);
        Assert.IsFalse(result);
    }
    [TestMethod]
    public void IsCoupled_EmptyString_ReturnsFalse()
    {
        bool result = LinkCoupler.IsCoupled(string.Empty);
        Assert.IsFalse(result);
    }



    [TestMethod]
    public void FirstDecoupledLink_CoupledString_ReturnsFirstUrl()
    {
        string result = LinkCoupler.FirstDecoupledLink($"https://foo.com{S}https://bar.com");
        Assert.AreEqual("https://foo.com", result);
    }
    [TestMethod]
    public void FirstDecoupledLink_SingleUrl_ReturnsUrl()
    {
        string result = LinkCoupler.FirstDecoupledLink("https://foo.com");
        Assert.AreEqual("https://foo.com", result);
    }
    [TestMethod]
    public void FirstDecoupledLink_ThreeUrls_ReturnsFirstOnly()
    {
        string result = LinkCoupler.FirstDecoupledLink($"https://foo.com{S}https://bar.com{S}https://baz.com");
        Assert.AreEqual("https://foo.com", result);
    }
    #endregion // Shamelessly written by AI
}