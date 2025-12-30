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

    /// <summary>
    /// How long to wait between opening each next Visual Studio solution, in milliseconds.<br/>
    /// A value of at least ~5000 is recommended to allow VS enough time to load the solutions
    /// and place them in the Windows task bar in order.
    /// </summary>
    public static int SlnDelayMs => AzureSpreadsheet.Instance.Config.SlnDelayMs;

    /// <summary>
    /// How long to wait between opening each next URL link, in milliseconds.<br/>
    /// Set to 0 for no delay.
    /// </summary>
    public static int UrlDelayMs => AzureSpreadsheet.Instance.Config.UrlDelayMs;
}
