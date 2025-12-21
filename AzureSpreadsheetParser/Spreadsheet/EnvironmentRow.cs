namespace AzureSpreadsheetParser.Spreadsheet;

public class EnvironmentRow
{
    /// <summary>
    /// <example><code>MyTool</code></example>
    /// </summary>
    public string Tool { get; set; }

    // Local

    /// <summary>
    /// <example><code>C:/Users/me/source/repos/MyTool/MyOrg.MyProject.MyTool</code></example>
    /// </summary>
    public string Folder { get; set; }

    /// <summary>
    /// <example><code>C:/Users/me/source/repos/MyTool/MyOrg.MyProject.MyTool/MyOrg.MyProject.MyTool.sln</code></example>
    /// </summary>
    public string Solution { get; set; }

    // Dev Ops
    /// <summary>
    /// <example><code>MyTool</code></example>
    /// </summary>
    public string DevOpsRepoName { get; set; }

    /// <summary>
    /// <example><code>https://dev.azure.com/dscnoramreturns/SupplyChain/_release?_a=releases&amp;view=mine&amp;definitionId=141</code></example>
    /// </summary>
    public string Pipeline { get; set; }

    /// <summary>
    /// <example><code>https://dev.azure.com/dscnoramreturns/SupplyChain/_release?_a=releases&amp;view=mine&amp;definitionId=141</code></example>
    /// </summary>
    public string Release { get; set; }

    // Portal

    /// <summary>
    /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.KeyVault/vaults/dev-myorg-mytool-kv/secrets</code></example>
    /// </summary>
    public string KeyVault { get; set; }

    /// <summary>
    /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Insights/components/dev-myorg-mytool-applicationinsights/overview</code></example>
    /// </summary>
    public string AppInsights { get; set; }

    /// <summary>
    /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Web/sites/dev-myorg-mytool-api/appServices</code></example>
    /// </summary>
    public string ApiAppService { get; set; }

    /// <summary>
    /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Web/sites/dev-myorg-mytool-api/appServices</code></example>
    /// </summary>
    public string WebAppService { get; set; }

    /// <summary>
    /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Web/sites/dev-myorg-mytool-api/appServices</code></example>
    /// </summary>
    public string HandlersAppService { get; set; }

    /// <summary>
    /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Web/sites/dev-myorg-mytool-api/appServices</code></example>
    /// </summary>
    public string FailedMessageHandlersAppService { get; set; }

    /// <summary>
    /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Web/sites/dev-myorg-mytool-functions/appServices</code></example>
    /// </summary>
    public string FunctionApp { get; set; }

    /// <summary>
    /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Sql/servers/devmyorgmytoolsql/overview</code></example>
    /// </summary>
    public string SqlServer { get; set; }

    /// <summary>
    /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Sql/servers/devmyorgmytoolsql/databases/DevMyOrgMyToolSQL/overview</code></example>
    /// </summary>
    public string SqlDatabase { get; set; }

    /// <summary>
    /// <example><code>https://portal.azure.com/#@myorg.onmicrosoft.com/resource/subscriptions/ffffffff-ffff-ffff-ffff-ffffffffffff/resourceGroups/Dev-MyTool/providers/Microsoft.Storage/storageAccounts/devmyorgmytoolstorage/containersList</code></example>
    /// </summary>
    public string Storage { get; set; }
}
