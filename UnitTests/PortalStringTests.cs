using PowerAzureRun.AzureConfigParser.Models;
using PowerAzureRun.Shared.Util;
using System.Reflection;

namespace Community.PowerToys.Run.Plugin.PowerAzureRun.UnitTests;

#pragma warning disable VSSpell001 // Spell Check
[TestClass]
public sealed class PortalStringTests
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
    public void TestParsing()
    {
        var devMyOrgMyToolKv = new PortalString("https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyResourceGroup/providers/Microsoft.KeyVault/vaults/dev-myorg-mytool-kv/secrets");
        TestDevMyOrgMyToolKv(devMyOrgMyToolKv);
    }

    /// <summary>
    /// This is the meat of <see cref="TestParsing"/>.<br/>
    /// We want to reuse the exact same functionality in <see cref="TestDecoupling"/>, because in this context, coupled portal strings should ignore everything past the first URL.<br/>
    /// (Multiple URLs are a very niche use case; we really don't want to bend over backwards to accommodate them flawlessly.)
    /// </summary>
    private void TestDevMyOrgMyToolKv(PortalString devMyOrgMyToolKv)
    {
        if (!devMyOrgMyToolKv.Url!.StartsWith("https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyResourceGroup/providers/Microsoft.KeyVault/vaults/dev-myorg-mytool-kv/secrets"))
            throw new ArgumentException($"Please supply a valid URL to {nameof(TestDevMyOrgMyToolKv)}.", nameof(devMyOrgMyToolKv));

        string[] urlSplit = (string[])devMyOrgMyToolKv.GetType().GetProperty("UrlSplit", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(devMyOrgMyToolKv)!;
        Assert.IsNotNull(urlSplit);
        Assert.AreEqual(13, urlSplit.Length);

        Assert.AreEqual("https:", urlSplit[0]);
        Assert.AreEqual("portal.azure.com", urlSplit[1]);
        Assert.AreEqual("#@myorg.onmicrosoft.com", urlSplit[2]);
        Assert.AreEqual("resource", urlSplit[3]);
        Assert.AreEqual("subscriptions", urlSplit[4]);
        Assert.AreEqual("ffffffff-ffff-ffff-ffff-ffffffffffff", urlSplit[5]);
        Assert.AreEqual("resourceGroups", urlSplit[6]);
        Assert.AreEqual("Dev-MyResourceGroup", urlSplit[7]);
        Assert.AreEqual("providers", urlSplit[8]);
        Assert.AreEqual("Microsoft.KeyVault", urlSplit[9]);
        Assert.AreEqual("vaults", urlSplit[10]);
        Assert.AreEqual("dev-myorg-mytool-kv", urlSplit[11]);
        Assert.AreEqual("secrets", urlSplit[12]);

        Assert.AreEqual("@myorg.onmicrosoft.com", devMyOrgMyToolKv.Tenant);
        Assert.AreEqual("ffffffff-ffff-ffff-ffff-ffffffffffff", devMyOrgMyToolKv.SubscriptionId);
        Assert.AreEqual("Dev-MyResourceGroup", devMyOrgMyToolKv.ResourceGroupName);
        Assert.AreEqual("Microsoft.KeyVault", devMyOrgMyToolKv.ResourceTypeName);
        Assert.AreEqual("vaults", devMyOrgMyToolKv.ResourceSubdomain);
        Assert.AreEqual("dev-myorg-mytool-kv", devMyOrgMyToolKv.ResourceName);
        Assert.AreEqual("secrets", devMyOrgMyToolKv.NavigateTo);

        Assert.AreEqual("Key vault", devMyOrgMyToolKv.FriendlyName);
    }

    [TestMethod]
    public void TestDecoupling()
    {
        string[] urls = [
            "https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyResourceGroup/providers/Microsoft.KeyVault/vaults/dev-myorg-mytool-kv/secrets",
            "https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/QA-MyResourceGroup/providers/Microsoft.KeyVault/vaults/qa-myorg-mytool-kv/secrets",
            "https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/UT-MyResourceGroup/providers/Microsoft.KeyVault/vaults/ut-myorg-mytool-kv/secrets",
            "https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Prod-MyResourceGroup/providers/Microsoft.KeyVault/vaults/prod-myorg-mytool-kv/secrets",
            ];
        string coupledUrl = LinkCoupler.Couple(urls);

        // For my sanity
        Assert.AreEqual(coupledUrl,
            urls[0] + LinkCoupler.DecoupleSeparator
            + urls[1] + LinkCoupler.DecoupleSeparator
            + urls[2] + LinkCoupler.DecoupleSeparator
            + urls[3]
            );

        var first = LinkCoupler.FirstDecoupledLink(coupledUrl);
        Assert.AreEqual(urls[0], first);

        var decoupled = LinkCoupler.Decouple(coupledUrl);
        CollectionAssert.AreEqual(urls, decoupled);

        var allEnvsMyOrgMyToolKv = new PortalString(coupledUrl);
        Assert.IsNotNull(allEnvsMyOrgMyToolKv);

        // Pass in all envs, and trust that it will be treated as just the first (dev).
        TestDevMyOrgMyToolKv(allEnvsMyOrgMyToolKv);
    }
}
