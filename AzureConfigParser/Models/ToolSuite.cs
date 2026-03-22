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

    // Local

    /// <summary>
    /// <example><code>C:/Users/me/source/repos/MyTool/MyOrg.MyProject.MyTool</code></example>
    /// </summary>
    [JsonProperty("__Folder"), JsonConverter(typeof(LinkCoupler.CoupledStringConverter))]
    public string Folder { get; set; }

    /// <summary>
    /// <example><code>C:/Users/me/source/repos/MyTool/MyOrg.MyProject.MyTool/MyOrg.MyProject.MyTool.sln</code></example>
    /// </summary>
    [JsonConverter(typeof(LinkCoupler.CoupledStringConverter))]
    public string Solution { get; set; }

    public DevOpsSuite DevOps { get; set; }
    public PortalSuite Portal { get; set; }

    public ToolSuite(){ }

    public void FillRoot()
    {
        DevOps.FillRoot(this);
        Portal.FillRoot(this);

    }
    private string GetDebuggerDisplay()
    {
        return $"{{{ToolName}}}";
    }

    public static ToolSuite CreateFake(string toolName, bool randomizeNumbers = false)
    {
        try
        {
            string MyTool = toolName.Replace(" ", "");
            string mytool = MyTool.ToLowerInvariant();
            string my_tool = mytool; //StringUtil.ToLowercaseDashed(MyTool);

            // [1, int.MaxValue]
            int HashMyTool(string salt, int defaultIfNotRandomized)
            {
                if (!randomizeNumbers)
                    return defaultIfNotRandomized;

                return 100 + (RandomUtil.ToHashMax($"{MyTool}{salt}") % 999);
            }

            ToolSuite suite = new ToolSuite()
            {
                ToolName = toolName,
                IsEnabled = DebugUtil.IsDebug,

                Folder = $"C:/Users/me/source/repos/{MyTool}/MyOrg.{MyTool}",
                Solution = $"C:/Users/me/source/repos/{MyTool}/MyOrg.{MyTool}/{MyTool}.sln",

                DevOps = DevOpsSuite(),
                Portal = PortalSuite(),
            };
            suite.FillRoot();
            return suite;

            DevOpsSuite DevOpsSuite()
            {
                return new DevOpsSuite()
                {
                    RepoName = MyTool,
                    Pipelines = Pipelines(),
                    Releases = Releases(),
                };

                string Couple(string format)
                {
                    var range = Enumerable.Range(1, 3).Select(i => format.Replace("{i}", i.ToString()));
                    return LinkCoupler.Couple(range);
                }

                DevOpsPipelineStringSuite Pipelines()
                {
                    return new DevOpsPipelineStringSuite()
                    {
                        Dev_Gated = $"https://dev.azure.com/{AzureConfig.DevOpsRepoOrganizationName}/{AzureConfig.DevOpsRepoProjectName}/_build?definitionId={HashMyTool("qaPipeline", 123)}",
                        QA_CI = $"https://dev.azure.com/{AzureConfig.DevOpsRepoOrganizationName}/{AzureConfig.DevOpsRepoProjectName}/_build?definitionId={HashMyTool("qaPipeline", 456)}",
                        UT_Prod_Release = Couple($"https://dev.azure.com/{AzureConfig.DevOpsRepoOrganizationName}/{AzureConfig.DevOpsRepoProjectName}/_build?definitionId={{i}}{{i}}{{i}}"),
                    };
                }

                DevOpsReleaseStringSuite Releases()
                {
                    return new DevOpsReleaseStringSuite()
                    {
                        Dev = $"https://dev.azure.com/{AzureConfig.DevOpsRepoOrganizationName}/{AzureConfig.DevOpsRepoProjectName}/_release?_a=releases&view=mine&definitionId={HashMyTool("utprodRelease", 123)}",
                        QA = $"https://dev.azure.com/{AzureConfig.DevOpsRepoOrganizationName}/{AzureConfig.DevOpsRepoProjectName}/_release?_a=releases&view=mine&definitionId={HashMyTool("qaRelease", 456)}",
                        UT_Prod = Couple($"https://dev.azure.com/{AzureConfig.DevOpsRepoOrganizationName}/{AzureConfig.DevOpsRepoProjectName}/_release?_a=releases&view=mine&definitionId={{i}}{{i}}{{i}}"),
                    };
                }
            }

            PortalSuite PortalSuite()
            {
                return new PortalSuite()
                {
                    AppInsights = PortalStringSuite($"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{{Env}}-{MyTool}/providers/Microsoft.Insights/components/{{env}}-myorg-{my_tool}-applicationinsights{{i}}/overview", true),
                    KeyVault = PortalStringSuite($"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{{Env}}-{MyTool}/providers/Microsoft.KeyVault/vaults/{{env}}-myorg-{my_tool}-kv/secrets"),
                    Apps = AppSuite(),
                    SqlServer = PortalStringSuite($"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{{Env}}-{MyTool}/providers/Microsoft.Sql/servers/{{env}}myorg{mytool}sql/overview"),
                    SqlDatabase = PortalStringSuite($"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{{Env}}-{MyTool}/providers/Microsoft.Sql/servers/{{env}}myorg{mytool}sql/databases/{{Env}}MyOrg{MyTool}SQL/overview"),
                    Storage = PortalStringSuite($"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{{Env}}-{MyTool}/providers/Microsoft.Storage/storageAccounts/{{env}}myorg{mytool}storage/containersList"),
                };

                PortalStringSuite PortalStringSuite(string format, bool coupleProd = false)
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

                PortalSuite.AppSuite AppSuite()
                {
                    return new AppSuite()
                    {
                        Api = PortalStringSuite($"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{{Env}}-{MyTool}/providers/Microsoft.Web/sites/{{env}}-myorg-{my_tool}-api/appServices"),
                        Apim = PortalStringSuite($"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{{Env}}-{MyTool}/providers/Microsoft.ApiManagement/service/{{env}}-myorg-{my_tool}-apim/overview"),
                        Web = PortalStringSuite($"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{{Env}}-{MyTool}/providers/Microsoft.Web/sites/{{env}}-myorg-{my_tool}-web/appServices"),
                        Url = PortalStringSuite($"https://{{env}}-myorg-{my_tool}.azurewebsites.net/index"),
                        Handlers = PortalStringSuite($"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{{Env}}-{MyTool}/providers/Microsoft.Web/sites/{{env}}-myorg-{my_tool}-handlers/appServices"),
                        FailedMessageHandlers = PortalStringSuite($"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{{Env}}-{MyTool}/providers/Microsoft.Web/sites/{{env}}-myorg-{my_tool}-fmp/appServices"),
                        Functions = PortalStringSuite($"https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/{{Env}}-{MyTool}/providers/Microsoft.Web/sites/{{env}}-myorg-{my_tool}-functions/appServices")
                    };
                }
            }
        } catch (Exception ex)
        {
            ex.Show();
            throw;
        }
    }
}
