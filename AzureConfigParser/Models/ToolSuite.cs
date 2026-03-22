using AzureConfigParser.Models.StringSuites;
using Newtonsoft.Json;
using PowerAzureRun.Shared.Extensions;
using PowerAzureRun.Shared.Util;
using System.Diagnostics;
using static AzureConfigParser.Models.PortalSuite;

namespace AzureConfigParser.Models;

[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
public class ToolSuite
{
    /// <summary>
    /// <example><code>MyTool</code></example>
    /// </summary>
    public required string ToolName { get; set; }
    public bool IsEnabled { get; set; } = true;

    [JsonIgnore]
    public string ToolNameSearch => ToolName.ToLowerInvariant().Replace(" ", "");

    /// <summary>
    /// <example><code>C:/Users/me/source/repos/MyTool/MyOrg.MyProject.MyTool</code></example>
    /// </summary>
    [JsonProperty("__Folder"), JsonConverter(typeof(LinkCoupler.CoupledStringConverter))]
    public string? Folder { get; set; }

    /// <summary>
    /// <example><code>C:/Users/me/source/repos/MyTool/MyOrg.MyProject.MyTool/MyOrg.MyProject.MyTool.sln</code></example>
    /// </summary>
    [JsonConverter(typeof(LinkCoupler.CoupledStringConverter))]
    public string? Solution { get; set; }

    public DevOpsSuite DevOps { get; set; } = null!;
    public PortalSuite Portal { get; set; } = null!;

    public ToolSuite(){ }

    public void FillRoot()
    {
        DevOps.FillRoot(this);
        Portal.FillRoot(this);
    }

    public static ToolSuite CreateFake(string toolName, bool randomizeNumbers = false)
    {
        try
        {
            var fake = new FakeCreationParams(toolName.Replace(" ", ""))
            {
                RandomizeNumbers = randomizeNumbers
            };

            ToolSuite suite = new ToolSuite()
            {
                ToolName = toolName,
                IsEnabled = DebugUtil.IsDebug,

                Folder = $"C:/Users/me/source/repos/{fake.MyTool}/MyOrg.{fake.MyTool}",
                Solution = $"C:/Users/me/source/repos/{fake.MyTool}/MyOrg.{fake.MyTool}/{fake.MyTool}.sln",

                DevOps = CreateFakeDevOpsSuite(fake),
                Portal = CreateFakePortalSuite(fake),
            };
            suite.FillRoot();
            return suite;

        } catch (Exception ex)
        {
            ex.Show();
            throw;
        }
    }

    private class FakeCreationParams
    {
        public FakeCreationParams(string MyTool)
        {
            this.MyTool = MyTool;
            mytool = MyTool.ToLowerInvariant();
            my_tool = mytool; // (decided against dashing this) //StringUtil.ToLowercaseDashed(MyTool);
        }

        public string MyTool { get; private set; } = null!;
#pragma warning disable IDE1006 // Naming Styles
        public string mytool { get; private set; } = null!;
        public string my_tool { get; private set; } = null!;
#pragma warning restore IDE1006 // Naming Styles

        public bool RandomizeNumbers { get; init; }

        // [100, 999]
        public int GetHash(string salt, int defaultIfNotRandomized)
        {
            if (!RandomizeNumbers)
                return defaultIfNotRandomized;

            return RandomUtil.ToHashRange($"{MyTool}{salt}", 100, 999);
        }
    }


    private static DevOpsSuite CreateFakeDevOpsSuite(FakeCreationParams fake)
    {
        static string Couple(string format)
        {
            var range = Enumerable.Range(1, 3).Select(i => format.Replace("{i}", i.ToString()));
            return LinkCoupler.Couple(range);
        }

        return new DevOpsSuite()
        {
            RepoName = fake.MyTool,
            Pipelines = new DevOpsPipelineStringSuite()
            {
                Dev_Gated = $"https://dev.azure.com/{AzureConfig.DevOpsRepoOrganizationName}/{AzureConfig.DevOpsRepoProjectName}/_build?definitionId={fake.GetHash("qaPipeline", 123)}",
                QA_CI = $"https://dev.azure.com/{AzureConfig.DevOpsRepoOrganizationName}/{AzureConfig.DevOpsRepoProjectName}/_build?definitionId={fake.GetHash("qaPipeline", 456)}",
                UT_Prod_Release = Couple($"https://dev.azure.com/{AzureConfig.DevOpsRepoOrganizationName}/{AzureConfig.DevOpsRepoProjectName}/_build?definitionId={{i}}{{i}}{{i}}"),
            },
            Releases = new DevOpsReleaseStringSuite()
            {
                Dev = $"https://dev.azure.com/{AzureConfig.DevOpsRepoOrganizationName}/{AzureConfig.DevOpsRepoProjectName}/_release?_a=releases&view=mine&definitionId={fake.GetHash("utprodRelease", 123)}",
                QA = $"https://dev.azure.com/{AzureConfig.DevOpsRepoOrganizationName}/{AzureConfig.DevOpsRepoProjectName}/_release?_a=releases&view=mine&definitionId={fake.GetHash("qaRelease", 456)}",
                UT_Prod = Couple($"https://dev.azure.com/{AzureConfig.DevOpsRepoOrganizationName}/{AzureConfig.DevOpsRepoProjectName}/_release?_a=releases&view=mine&definitionId={{i}}{{i}}{{i}}"),
            }
        };
    }

    private static PortalSuite CreateFakePortalSuite(FakeCreationParams fake)
    {
        return new PortalSuite()
        {
            AppInsights = _FakePortalStringSuite($"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{{Env}}-{fake.MyTool}/providers/Microsoft.Insights/components/{{env}}-myorg-{fake.my_tool}-applicationinsights{{i}}/overview", true),
            KeyVault = _FakePortalStringSuite($"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{{Env}}-{fake.MyTool}/providers/Microsoft.KeyVault/vaults/{{env}}-myorg-{fake.my_tool}-kv/secrets"),
            Apps = _FakeAppSuite(fake),
            SqlServer = _FakePortalStringSuite($"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{{Env}}-{fake.MyTool}/providers/Microsoft.Sql/servers/{{env}}myorg{fake.mytool}sql/overview"),
            SqlDatabase = _FakePortalStringSuite($"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{{Env}}-{fake.MyTool}/providers/Microsoft.Sql/servers/{{env}}myorg{fake.mytool}sql/databases/{{Env}}MyOrg{fake.MyTool}SQL/overview"),
            Storage = _FakePortalStringSuite($"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{{Env}}-{fake.MyTool}/providers/Microsoft.Storage/storageAccounts/{{env}}myorg{fake.mytool}storage/containersList"),
        };

        static PortalStringSuite _FakePortalStringSuite(string format, bool coupleProd = false)
        {
            PortalString prod;
            string prodFormat = format.Replace("{Env}", "Prod").Replace("{env}", "prod")!;

            if (!coupleProd)
                prod = prodFormat.Replace("{i}", "")!;
            else
            {
                var range = Enumerable.Range(1, 3).Select(i => prodFormat.Replace("{i}", i.ToString()));
                prod = PortalString.FromMultiple(range);
            }

            format = format.Replace("{i}", "");
            return new PortalStringSuite()
            {
                Dev = format.Replace("{Env}", "Dev").Replace("{env}", "dev"),
                QA = format.Replace("{Env}", "QA").Replace("{env}", "qa"),
                UT = format.Replace("{Env}", "UT").Replace("{env}", "ut"),
                Prod = prod,
            };
        }

        static PortalSuite.AppSuite _FakeAppSuite(FakeCreationParams fake) => new AppSuite()
        {
            Api = _FakePortalStringSuite($"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{{Env}}-{fake.MyTool}/providers/Microsoft.Web/sites/{{env}}-myorg-{fake.my_tool}-api/appServices"),
            Apim = _FakePortalStringSuite($"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{{Env}}-{fake.MyTool}/providers/Microsoft.ApiManagement/service/{{env}}-myorg-{fake.my_tool}-apim/overview"),
            Web = _FakePortalStringSuite($"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{{Env}}-{fake.MyTool}/providers/Microsoft.Web/sites/{{env}}-myorg-{fake.my_tool}-web/appServices"),
            Url = _FakePortalStringSuite($"https://{{env}}-myorg-{fake.my_tool}.azurewebsites.net/index"),
            Handlers = _FakePortalStringSuite($"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{{Env}}-{fake.MyTool}/providers/Microsoft.Web/sites/{{env}}-myorg-{fake.my_tool}-handlers/appServices"),
            FailedMessageHandlers = _FakePortalStringSuite($"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{{Env}}-{fake.MyTool}/providers/Microsoft.Web/sites/{{env}}-myorg-{fake.my_tool}-fmp/appServices"),
            Functions = _FakePortalStringSuite($"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{{Env}}-{fake.MyTool}/providers/Microsoft.Web/sites/{{env}}-myorg-{fake.my_tool}-functions/appServices")
        };
    }

    private string GetDebuggerDisplay() => $"{{{ToolName}}}";
}
