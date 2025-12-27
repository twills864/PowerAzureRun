using ClosedXML.Excel;
using static AzureSpreadsheetParser.Spreadsheet.EnvironmentPage;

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


    public EnvironmentRow(string tool, string folder, string solution, string devOpsRepoName, string pipeline, string release, string keyVault, string appInsights, string apiAppService, string webAppService, string handlersAppService, string failedMessageHandlersAppService, string functionApp, string sqlServer, string sqlDatabase, string storage)
    {
        Tool = tool;
        Folder = folder;
        Solution = solution;
        DevOpsRepoName = devOpsRepoName;
        Pipeline = pipeline;
        Release = release;
        KeyVault = keyVault;
        AppInsights = appInsights;
        ApiAppService = apiAppService;
        WebAppService = webAppService;
        HandlersAppService = handlersAppService;
        FailedMessageHandlersAppService = failedMessageHandlersAppService;
        FunctionApp = functionApp;
        SqlServer = sqlServer;
        SqlDatabase = sqlDatabase;
        Storage = storage;
    }

    public EnvironmentRow(IXLRow row, EnvironmentRowIndex environmentRowIndex)
    {
        foreach (IXLCell cell in row.CellsUsed())
        {
            // TODO: Clean up
            if (environmentRowIndex.Tool == cell.Address.ColumnNumber)
                Tool = cell.GetString();
            else if (environmentRowIndex.Folder == cell.Address.ColumnNumber)
                Folder = cell.GetString();
            else if (environmentRowIndex.Solution == cell.Address.ColumnNumber)
                Solution = cell.GetString();
            else if (environmentRowIndex.DevOpsRepoName == cell.Address.ColumnNumber)
                DevOpsRepoName = cell.GetString();
            else if (environmentRowIndex.Pipeline == cell.Address.ColumnNumber)
                Pipeline = cell.GetString();
            else if (environmentRowIndex.Release == cell.Address.ColumnNumber)
                Release = cell.GetString();
            else if (environmentRowIndex.KeyVault == cell.Address.ColumnNumber)
                KeyVault = cell.GetString();
            else if (environmentRowIndex.AppInsights == cell.Address.ColumnNumber)
                AppInsights = cell.GetString();
            else if (environmentRowIndex.ApiAppService == cell.Address.ColumnNumber)
                ApiAppService = cell.GetString();
            else if (environmentRowIndex.WebAppService == cell.Address.ColumnNumber)
                WebAppService = cell.GetString();
            else if (environmentRowIndex.HandlersAppService == cell.Address.ColumnNumber)
                HandlersAppService = cell.GetString();
            else if (environmentRowIndex.FailedMessageHandlersAppService == cell.Address.ColumnNumber)
                FailedMessageHandlersAppService = cell.GetString();
            else if (environmentRowIndex.FunctionApp == cell.Address.ColumnNumber)
                FunctionApp = cell.GetString();
            else if (environmentRowIndex.SqlServer == cell.Address.ColumnNumber)
                SqlServer = cell.GetString();
            else if (environmentRowIndex.SqlDatabase == cell.Address.ColumnNumber)
                SqlDatabase = cell.GetString();
            else if (environmentRowIndex.Storage == cell.Address.ColumnNumber)
                Storage = cell.GetString();
        }
    }

    private string[] GetArrayValuesForKeyCell(IXLCell keyCell)
    {
        var values = new List<string>();

        IXLCell next = keyCell.CellRight();
        string nextValue;
        while (!string.IsNullOrWhiteSpace(nextValue = next.GetString()))
        {
            values.Add(nextValue);
            next = next.CellRight();
        }

        return values.ToArray();
    }
}
