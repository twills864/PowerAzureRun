namespace AzureSpreadsheetParser.Spreadsheet;

/// <summary>Might not need this page</summary>
public class ResourceGroupsPage
{
    public List<(string name, string id, string subscriptionId)> Rows { get; set; }
}
