namespace AzureSpreadsheetParser.Spreadsheet;

/// <summary>Might not need this page</summary>
public class SubscriptionsPage
{
    public List<(string name, Guid id)> Rows { get; set; }
}
