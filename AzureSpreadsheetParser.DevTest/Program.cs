using AzureSpreadsheetParser.Models;

namespace AzureSpreadsheetParser.DevTest;

internal class Program
{
    static void Main(string[] args)
    {
        using var _ = Jello.World();

        TestPortalString();
        TestConfig();
    }


    static void TestPortalString()
    {
        var p = new PortalString("https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.KeyVault/vaults/dev-myorg-mytool-kv/secrets");
        var x = p.FriendlyName;
    }

    static void TestConfig()
    {
        var s = Configuration.RepoOrganizationName;
        var s2 = Configuration.RepoProjectName;
        "Optional Breakpoint Here".StartsWith("");
    }
}



internal class Jello : IDisposable
{
    public static Jello World() => new Jello();
    private Jello()
    {
        Console.WriteLine($"Jello world! {DateTime.Now.ToString("h:mm:ss")}");
    }

    public void Dispose()
    {
        Console.WriteLine("\r\n\r\nPress any key to continue...");
        Console.ReadKey(true);
    }
}