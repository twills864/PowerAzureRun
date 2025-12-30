using ClosedXML.Excel;

namespace AzureSpreadsheetParser.Spreadsheet;

public class ConfigPage
{
    public static ConfigPage Instance { get; private set; } = null!;

    public string RepoOrganizationName { get; private set; } = null!;
    public string RepoProjectName { get; private set; } = null!;

    /// <summary>
    /// How long to wait between opening each next Visual Studio solution, in milliseconds.<br/>
    /// A value of at least ~5000 is recommended to allow VS enough time to load the solutions
    /// and place them in the Windows task bar in order.
    /// </summary>
    public int SlnDelayMs { get; private set; } = 5_000;

    /// <summary>
    /// How long to wait between opening each next URL link, in milliseconds.<br/>
    /// Set to 0 for no delay.
    /// </summary>
    public int UrlDelayMs { get; private set; } = 0;

    public ConfigPage(IXLWorksheet worksheet)
    {
        foreach (IXLCell cell in worksheet.Column("A")
                              .CellsUsed()
                              .Skip(1))
        {
            string key = cell.GetString();

            if (string.IsNullOrWhiteSpace(key))
                continue;

            switch (key)
            {
                case "Repo Organization Name":
                    RepoOrganizationName = cell.CellRight().GetString();
                    break;
                case "Repo Project Name":
                    RepoProjectName = cell.CellRight().GetString();
                    break;
                case "Sln Delay":
                    SlnDelayMs = cell.CellRight().GetValue<int>();
                    break;
                case "Url Delay":
                    UrlDelayMs = cell.CellRight().GetValue<int>();
                    break;
                default:
                    break;
            }
        }

        Instance = this;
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