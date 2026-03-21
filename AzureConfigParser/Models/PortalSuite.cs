using AzureConfigParser.Models.StringSuites;
using Newtonsoft.Json;
using PowerAzureRun.Shared.Util;
using System.Diagnostics;

namespace AzureConfigParser.Models;

[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
public class PortalSuite
{
    /// <summary>
    /// <example><code>MyTool</code></example>
    /// </summary>
    [JsonIgnore]
    public string ToolName => _Root.ToolName;

    /// <summary>
    /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Insights/components/dev-myorg-mytool-applicationinsights/overview</code></example>
    /// </summary>
    public PortalStringSuite AppInsights { get; set; }

    /// <summary>
    /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.KeyVault/vaults/dev-myorg-mytool-kv/secrets</code></example>
    /// </summary>
    public PortalStringSuite KeyVault { get; set; }

    /// <summary>
    /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Sql/servers/devmyorgmytoolsql/overview</code></example>
    /// </summary>
    public PortalStringSuite? SqlServer { get; set; }

    /// <summary>
    /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Sql/servers/devmyorgmytoolsql/databases/DevMyOrgMyToolSQL/overview</code></example>
    /// </summary>
    public PortalStringSuite? SqlDatabase { get; set; }

    /// <summary>
    /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Storage/storageAccounts/devmyorgmytoolstorage/containersList</code></example>
    /// </summary>
    public PortalStringSuite? Storage { get; set; }

    public AppSuite Apps { get; set; } = new();

    public IEnumerable<PortalStringSuite?> GetAllApps()
    {
        yield return KeyVault;
        yield return AppInsights;
        foreach (var app in Apps.GetAllApps())
            yield return app;
        yield return SqlServer;
        yield return SqlDatabase;
        yield return Storage;
    }
    public IEnumerable<PortalStringSuite> NonNullApps() => GetAllApps().Where(x => x is not null)!;


    private string ExampleResourceName => NonNullApps()
        .SelectMany(portalStringSuite => portalStringSuite!.AllEnvironmentStrings())
        .Where(portalStrings => portalStrings is not null)
        .FirstOrDefault()
        ?.ResourceName ?? "<None>";

    [JsonIgnore]
    public string _toolName => ExampleResourceName.SubstringBeforeLast("-") ?? ToolName;

    [JsonIgnore]
    public ToolSuite _Root { get; set; } = null!;
    public void FillRoot(ToolSuite root)
    {
        _Root = root;

        foreach (var app in NonNullApps())
            app!.FillRoot(root);

        Apps.FillRoot(this); // Some redundancy. Don't care.
    }
    private string GetDebuggerDisplay()
    {
        return $"{{{_toolName}-...}}";
    }


    [DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
    public class AppSuite
    {
        /// <summary>
        /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Web/sites/dev-myorg-mytool-api/appServices</code></example>
        /// </summary>
        public PortalStringSuite? Api { get; set; }

        /// <summary>
        /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.ApiManagement/service/dev-myorg-mytool-apim/overview</code></example>
        /// </summary>
        public PortalStringSuite? Apim { get; set; }

        /// <summary>
        /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Web/sites/dev-myorg-mytool-web/appServices</code></example>
        /// </summary>
        public PortalStringSuite? Web { get; set; }

        /// <summary>
        /// <example><code>https://dev-myorg-myapp.azurewebsites.net/index</code></example>
        /// </summary>
        public PortalStringSuite? Url { get; set; }

        /// <summary>
        /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Web/sites/dev-myorg-mytool-handlers/appServices</code></example>
        /// </summary>
        public PortalStringSuite? Handlers { get; set; }

        /// <summary>
        /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Web/sites/dev-myorg-mytool-fmp/appServices</code></example>
        /// </summary>
        public PortalStringSuite? FailedMessageHandlers { get; set; }

        /// <summary>
        /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Web/sites/dev-myorg-mytool-functions/appServices</code></example>
        /// </summary>
        public PortalStringSuite? Functions { get; set; }

        public IEnumerable<PortalStringSuite?> GetAllApps()
        {
            yield return Api;
            yield return Apim;
            yield return Web;
            yield return Url;
            yield return Handlers;
            yield return FailedMessageHandlers;
            yield return Functions;
        }

        [JsonIgnore]
        public string ToolName => _Parent.ToolName;
        [JsonIgnore]
        public PortalSuite _Parent { get; set; } = null!;
        public void FillRoot(PortalSuite parent)
        {
            _Parent = parent;

            foreach (var app in GetAllApps().Where(x => x is not null))
            {
                app!.FillRoot(_Parent._Root);
            }
        }
        private string GetDebuggerDisplay()
        {
            var notNullNames = new (PortalStringSuite? portal, string name)[]
                {
                    (Api, "Api"),
                    (Apim, "Apim"),
                    (Web, "Web"),
                    (Url, "Url"),
                    (Handlers, "Handlers"),
                    (FailedMessageHandlers, "FMP"),
                    (Functions, "Functions"),
                }
                .Where(tuple => tuple.portal != null)
                .Select(tuple => tuple.name.Bold());
            string apps = notNullNames.Any() ? string.Join("/", notNullNames) : "<None>".Italic()!;
            return $"{{{ToolName} - {apps}}}";
            //string name = Api.Replace("-api", $" - {apps}".Bold());
            //return $"{{{name}}}";
        }
    }
}
