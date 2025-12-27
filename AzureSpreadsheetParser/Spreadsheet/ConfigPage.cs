using ClosedXML.Excel;

namespace AzureSpreadsheetParser.Spreadsheet;

public class ConfigPage
{
    public static ConfigPage Instance { get; private set; } = null!;

    public string RepoOrganizationName { get; private set; } = null!;
    public string RepoProjectName { get; private set; } = null!;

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