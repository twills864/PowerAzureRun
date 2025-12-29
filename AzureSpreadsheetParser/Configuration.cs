using AzureSpreadsheetParser.Spreadsheet;

namespace AzureSpreadsheetParser;

public static class Configuration
{
    /// <summary>
    /// <example><code>myorganization</code></example>
    /// </summary>
    public static string RepoOrganizationName => AzureSpreadsheet.Instance.Config.RepoOrganizationName;

    /// <summary>
    /// <example><code>MyProject</code></example>
    /// </summary>
    public static string RepoProjectName => AzureSpreadsheet.Instance.Config.RepoProjectName;

    // TODO: Make configurable, add Firefox option
    public static string ChromePath => @"C:\Program Files\Google\Chrome\Application\chrome.exe";
}
