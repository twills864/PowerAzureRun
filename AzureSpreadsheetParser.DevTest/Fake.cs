using AzureSpreadsheetParser.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzureSpreadsheetParser.DevTest;

internal static class Fake
{
    private static (string mytool, string my_tool) GetToolNames(string toolName)
    {
        string MyTool = toolName;
        string mytool = MyTool.ToLowerInvariant();
        string my_tool = mytool; //StringUtil.ToLowercaseDashed(MyTool);
        return (mytool, my_tool);
    }

    public static ToolSuite ToolSuite(string MyTool)
    {
        (string mytool, string my_tool) = GetToolNames(MyTool);

        ToolSuite suite = new ToolSuite()
        {
            ToolName = MyTool,

            Folder = $"C:/Users/me/source/repos/{MyTool}/MyOrg.{MyTool}",
            Solution = $"C:/Users/me/source/repos/{MyTool}/MyOrg.{MyTool}/{MyTool}.sln",

            DevOps = Fake.DevOpsSuite(MyTool),
            Portal = Fake.PortalSuite(MyTool),
        };
        suite.FillRoot();
        return suite;
    }

    public static DevOpsSuite DevOpsSuite(string MyTool)
    {
        (string mytool, string my_tool) = GetToolNames(MyTool);

        return new DevOpsSuite()
        {
            RepoName = MyTool,
            Pipeline = $"https://dev.azure.com/{Configuration.RepoOrganizationName}/{Configuration.RepoProjectName}/_release?_a=releases&view=mine&definitionId={RandomUtil.ToNumberHash99($"{MyTool}/Pipeline")}",
            Release = $"https://dev.azure.com/{Configuration.RepoOrganizationName}/{Configuration.RepoProjectName}/_release?_a=releases&view=mine&definitionId={RandomUtil.ToNumberHash99($"{MyTool}/Release")}"
        };
    }

    public static PortalSuite PortalSuite(string MyTool)
    {
        (string mytool, string my_tool) = GetToolNames(MyTool);
        return new PortalSuite()
        {
            ToolName = MyTool,

            Dev = Fake.PortalEnvironmentSuite("Dev", MyTool),
            QA = Fake.PortalEnvironmentSuite("QA", MyTool),
            UT = Fake.PortalEnvironmentSuite("UT", MyTool),
            Prod = Fake.PortalEnvironmentSuite("Prod", MyTool),
        };
    }

    public static PortalEnvironmentSuite PortalEnvironmentSuite(string Env, string MyTool)
    {
        string env = Env.ToLower();
        (string mytool, string my_tool) = GetToolNames(MyTool);

        return new PortalEnvironmentSuite()
        {
            EnvironmentName = Env,

            KeyVault = $"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{Env}-{MyTool}/providers/Microsoft.KeyVault/vaults/{env}-myorg-{my_tool}-kv/secrets",
            AppInsights = $"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{Env}-{MyTool}/providers/Microsoft.Insights/components/{env}-myorg-{my_tool}-applicationinsights/overview",
            Apps = Fake.AppSuite(Env, MyTool),
            SqlServer = $"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{Env}-{MyTool}/providers/Microsoft.Sql/servers/{env}myorg{mytool}sql/overview",
            SqlDatabase = $"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{Env}-{MyTool}/providers/Microsoft.Sql/servers/{env}myorg{mytool}sql/databases/{Env}MyOrg{MyTool}SQL/overview",
            Storage = $"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{Env}-{MyTool}/providers/Microsoft.Storage/storageAccounts/{env}myorg{mytool}storage/containersList",
        };
    }

    public static PortalEnvironmentSuite.AppSuite AppSuite(string Env, string MyTool)
    {
        string env = Env.ToLower();
        (string mytool, string my_tool) = GetToolNames(MyTool);

        return new PortalEnvironmentSuite.AppSuite()
        {
            Api = $"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{Env}-{MyTool}/providers/Microsoft.Web/sites/{env}-myorg-{my_tool}-api/appServices",
            Web = $"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{Env}-{MyTool}/providers/Microsoft.Web/sites/{env}-myorg-{my_tool}-web/appServices",
            Handlers = $"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{Env}-{MyTool}/providers/Microsoft.Web/sites/{env}-myorg-{my_tool}-handlers/appServices",
            FailedMessageHandlers = $"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{Env}-{MyTool}/providers/Microsoft.Web/sites/{env}-myorg-{my_tool}-fmp/appServices",
            Functions = $"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{Env}-{MyTool}/providers/Microsoft.Web/sites/{env}-myorg-{my_tool}-functions/appServices"
        };
    }
}