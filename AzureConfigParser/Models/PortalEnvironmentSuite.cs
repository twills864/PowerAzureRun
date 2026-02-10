using PowerAzureRun.Shared.Util;
using System.Diagnostics;

namespace AzureConfigParser.Models;

[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
public class PortalEnvironmentSuite
{
    /// <summary>
    /// <example><code>Dev</code></example>
    /// </summary>
    public required string EnvironmentName { get; set; }

    /// <summary>
    /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.KeyVault/vaults/dev-myorg-mytool-kv/secrets</code></example>
    /// </summary>
    public PortalString? KeyVault { get; set; }

    /// <summary>
    /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Insights/components/dev-myorg-mytool-applicationinsights/overview</code></example>
    /// </summary>
    public PortalString? AppInsights { get; set; }

    public AppSuite Apps { get; set; } = new();

    [DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
    public class AppSuite
    {
        /// <summary>
        /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Web/sites/dev-myorg-mytool-api/appServices</code></example>
        /// </summary>
        public PortalString? Api { get; set; }

        /// <summary>
        /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Web/sites/dev-myorg-mytool-web/appServices</code></example>
        /// </summary>
        public PortalString? Web { get; set; }

        /// <summary>
        /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Web/sites/dev-myorg-mytool-handlers/appServices</code></example>
        /// </summary>
        public PortalString? Handlers { get; set; }

        /// <summary>
        /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Web/sites/dev-myorg-mytool-fmp/appServices</code></example>
        /// </summary>
        public PortalString? FailedMessageHandlers { get; set; }

        /// <summary>
        /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Web/sites/dev-myorg-mytool-functions/appServices</code></example>
        /// </summary>
        public PortalString? Functions { get; set; }

        public IEnumerable<PortalString?> GetAllApps()
        {
            yield return Api;
            yield return Web;
            yield return Handlers;
            yield return FailedMessageHandlers;
            yield return Functions;
        }

        public PortalEnvironmentSuite _Parent { get; set; } = null!;
        public ToolSuite _Root { get; set; }
        public void FillRoot(ToolSuite root, PortalEnvironmentSuite parent)
        {
            _Root = root;
            _Parent = parent;
        }
        private string GetDebuggerDisplay()
        {
            var notNull = new (PortalString? portal, string name)[]
                {
                    (Api, "Api"),
                    (Web, "Web"),
                    (Handlers, "Handlers"),
                    (FailedMessageHandlers, "FMP"),
                    (Functions, "Functions"),
                }
                .Where(tuple => tuple.portal != null)
                .Select(tuple => tuple.name.Bold());
            string apps = notNull.Any() ? string.Join("/", notNull) : "<None>".Italic();
            string name = Api.ResourceName.Replace("-api", $" - {apps}".Bold());
            return $"{{{name}}}";
        }
    }

    /// <summary>
    /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Sql/servers/devmyorgmytoolsql/overview</code></example>
    /// </summary>
    public PortalString? SqlServer { get; set; }

    /// <summary>
    /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Sql/servers/devmyorgmytoolsql/databases/DevMyOrgMyToolSQL/overview</code></example>
    /// </summary>
    public PortalString? SqlDatabase { get; set; }

    /// <summary>
    /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Storage/storageAccounts/devmyorgmytoolstorage/containersList</code></example>
    /// </summary>
    public PortalString? Storage { get; set; }

    public IEnumerable<PortalString?> GetAllApps()
    {
        yield return KeyVault;
        yield return AppInsights;
        foreach (var app in Apps.GetAllApps())
            yield return app;
        yield return SqlServer;
        yield return SqlDatabase;
        yield return Storage;
    }

    public string _toolName => GetAllApps().FirstOrDefault(x => x is not null)?.ResourceName?.SubstringBeforeLast("-") ?? _Parent.ToolName;

    public PortalSuite _Parent { get; set; } = null!;
    public ToolSuite _Root { get; set; } = null!;
    public void FillRoot(ToolSuite root, PortalSuite parent)
    {
        _Root = root;
        _Parent = parent;
        Apps.FillRoot(root, this);
    }
    private string GetDebuggerDisplay()
    {
        return $"{{{_toolName}-...}}";
    }
}
