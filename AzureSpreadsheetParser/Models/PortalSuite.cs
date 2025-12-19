using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AzureSpreadsheetParser.Models;

public class PortalSuite
{
    /// <summary>
    /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.KeyVault/vaults/dev-myorg-mytool-kv/secrets</code></example>
    /// </summary>
    public string KeyVault { get; set; }

    /// <summary>
    /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Insights/components/dev-myorg-mytool-applicationinsights/overview</code></example>
    /// </summary>
    public string AppInsights { get; set; }

    public AppSuite App { get; set; }

    /// <summary>
    /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Sql/servers/devmytoolsql/overview</code></example>
    /// </summary>
    public string SqlServer { get; set; }

    /// <summary>
    /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Sql/servers/devmytoolsql/databases/DevMyToolSQL/overview</code></example>
    /// </summary>
    public string SqlDatabase { get; set; }

    /// <summary>
    /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Storage/storageAccounts/devorgmytoolstorage/containersList</code></example>
    /// </summary>
    public string Storage { get; set; }

    public class AppSuite
    {
        /// <summary>
        /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Web/sites/dev-myorg-mytool-api/appServices</code></example>
        /// </summary>
        public string Api { get; set; }

        /// <summary>
        /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Web/sites/dev-myorg-mytool-web/appServices</code></example>
        /// </summary>
        public string Web { get; set; }

        /// <summary>
        /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Web/sites/dev-myorg-mytool-handlers/appServices</code></example>
        /// </summary>
        public string Handlers { get; set; }

        /// <summary>
        /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Web/sites/dev-myorg-mytool-fmp/appServices</code></example>
        /// </summary>
        public string FailedMessageHandlers { get; set; }

        /// <summary>
        /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Web/sites/dev-myorg-mytool-functions/appServices</code></example>
        /// </summary>
        public string Functions { get; set; }
    }
}
