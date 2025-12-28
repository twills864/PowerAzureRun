using AzureSpreadsheetParser.Models;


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
    public void TestSpreadsheetParsing()
    {
        var Base = new PortalString("https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyResourceGroup/providers/Microsoft.KeyVault/vaults/dev-myorg-mytool-kv/secrets");

        string[] urlSplit = (string[])Base.GetType().GetProperty("UrlSplit", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(Base)!;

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

        Assert.AreEqual("@myorg.onmicrosoft.com", Base.Tenant);
        Assert.AreEqual("ffffffff-ffff-ffff-ffff-ffffffffffff", Base.SubscriptionId);
        Assert.AreEqual("Dev-MyResourceGroup", Base.ResourceGroupName);
        Assert.AreEqual("Microsoft.KeyVault", Base.ResourceTypeName);
        Assert.AreEqual("vaults", Base.ResourceSubdomain);
        Assert.AreEqual("dev-myorg-mytool-kv", Base.ResourceName);
        Assert.AreEqual("secrets", Base.NavigateTo);

        Assert.AreEqual("Key vault", Base.FriendlyName);
    }
}






