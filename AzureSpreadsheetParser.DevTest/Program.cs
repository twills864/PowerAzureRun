using AzureSpreadsheetParser.Models;
using System.Text;

namespace AzureSpreadsheetParser.DevTest;

internal class Program
{
    static void Main(string[] args)
    {
        using var _ = Jello.World();

        //var suites = FakeTestSuite();
        //PrintSuitesForSpreadsheet(suites);
        //AutoCompleteTesting.TestAutoComplete(suites);
    }




    public static List<ToolSuite> FakeTestSuite(bool setClipboard = true)
    {
        string[] fakeTools = ["Back Scratcher", "Hacker Hacker", "Cat Remover", "Shake Zuler", "Mic Ruler", "Old Schooler"];
        string Env = "Dev";
        string env = Env.ToLower(); ;

        var suites = fakeTools.Select(Fake.ToolSuite).ToList();

        if (setClipboard)
        {
            var serialized = DbStringUtil.SetClipboard(suites);
            Console.WriteLine(serialized);
        }

        //var test = suites[0].Portal.Dev.SqlDatabase;

        return suites;
    }

    static void PrintSuitesForSpreadsheet(List<ToolSuite> suites)
    {
        static string?[] appendTo(ToolSuite t, Func<PortalSuite, PortalEnvironmentSuite?> env)
        {
            var e = env(t.Portal);
            return [
                t.ToolName, t.Folder, t.Solution,
                t.DevOps.RepoName, t.DevOps.Pipeline, t.DevOps.Release,
                e?.KeyVault, e?.AppInsights,
                e?.Apps.Api, e?.Apps.Web, e?.Apps.Handlers, e?.Apps.FailedMessageHandlers, e?.Apps.Functions,
                e?.SqlServer, e?.SqlDatabase, e?.Storage
            ];
        }

        Func<PortalSuite, PortalEnvironmentSuite?>[] envFuncs = [
            p => p.Dev,
            p => p.QA,
            p => p.UT,
            p => p.Prod
        ];

        foreach (var envFunc in envFuncs)
        {
            var sb = new StringBuilder();

            foreach (var suite in suites)
            {
                foreach (var item in appendTo(suite, envFunc))
                    sb.Append(item ?? "").Append('\t');

                sb.Length -= 1; // Trim \t
                sb.AppendLine();
            }

            string copy = sb.ToString().TrimEnd('\t');
            DbStringUtil.SetClipboard(copy);
            System.Diagnostics.Debugger.Break();
        }
    }

    static List<ToolSuite> FakeTestSuite_Manual()
    {
        string[] fakeTools = ["BackScratcher", "HackerHacker", "CatRemover", "ShakeZuler", "MicRuler", "OldSchooler"];
        string Env = "Dev";
        string env = Env.ToLower();

        var suites = new List<ToolSuite>(fakeTools.Length);

        foreach (var MyTool in fakeTools)
        {
            string mytool = MyTool.ToLowerInvariant();
            string my_tool = mytool; //StringUtil.ToLowercaseDashed(MyTool);

            ToolSuite suite = new ToolSuite()
            {
                ToolName = MyTool,

                Folder = $"C:/Users/me/source/repos/{MyTool}/MyOrg.{MyTool}",
                Solution = $"C:/Users/me/source/repos/{MyTool}/MyOrg.{MyTool}/{MyTool}.sln",

                DevOps = new DevOpsSuite()
                {
                    RepoName = MyTool,

                    Pipeline = $"https://dev.azure.com/{Configuration.RepoOrganizationName}/{Configuration.RepoProjectName}/_release?_a=releases&view=mine&definitionId={RandomUtil.ToNumberHash99($"{MyTool}/Pipeline")}",
                    Release = $"https://dev.azure.com/{Configuration.RepoOrganizationName}/{Configuration.RepoProjectName}/_release?_a=releases&view=mine&definitionId={RandomUtil.ToNumberHash99($"{MyTool}/Release")}"
                },

                Portal = new PortalSuite()
                {
                    ToolName = MyTool,

                    Dev = new PortalEnvironmentSuite()
                    {
                        EnvironmentName = "Dev",

                        KeyVault = $"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{Env}-{MyTool}/providers/Microsoft.KeyVault/vaults/{env}-myorg-{my_tool}-kv/secrets",
                        AppInsights = $"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{Env}-{MyTool}/providers/Microsoft.Insights/components/{env}-myorg-{my_tool}-applicationinsights/overview",
                        Apps = new PortalEnvironmentSuite.AppSuite()
                        {
                            Api = $"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{Env}-{MyTool}/providers/Microsoft.Web/sites/{env}-myorg-{my_tool}-api/appServices",
                            Web = $"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{Env}-{MyTool}/providers/Microsoft.Web/sites/{env}-myorg-{my_tool}-web/appServices",
                            Handlers = $"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{Env}-{MyTool}/providers/Microsoft.Web/sites/{env}-myorg-{my_tool}-handlers/appServices",
                            FailedMessageHandlers = $"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{Env}-{MyTool}/providers/Microsoft.Web/sites/{env}-myorg-{my_tool}-fmp/appServices",
                            Functions = $"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{Env}-{MyTool}/providers/Microsoft.Web/sites/{env}-myorg-{my_tool}-functions/appServices"
                        },
                        SqlServer = $"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{Env}-{MyTool}/providers/Microsoft.Sql/servers/{env}myorg{mytool}sql/overview",
                        SqlDatabase = $"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{Env}-{MyTool}/providers/Microsoft.Sql/servers/{env}myorg{mytool}sql/databases/{Env}MyOrg{MyTool}SQL/overview",
                        Storage = $"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{Env}-{MyTool}/providers/Microsoft.Storage/storageAccounts/{env}myorg{mytool}storage/containersList",
                    }
                }
            };
            suite.FillRoot();
            suites.Add(suite);
        }

        var serialized = DbStringUtil.SetClipboard(suites);
        Console.WriteLine(serialized);

        var test = suites[0].Portal.Dev.SqlDatabase;

        return suites;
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