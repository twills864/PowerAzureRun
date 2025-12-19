namespace AzureSpreadsheetParser.Spreadsheet;

public class AzureSpreadsheet
{
    // Might not need these two
    public ResourceGroupsPage ResourceGroups { get; set; }
    public SubscriptionsPage Subscriptions { get; set; }

    public EnvironmentPage Dev { get; set; }
    public EnvironmentPage QA { get; set; }
}
