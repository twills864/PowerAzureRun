using ClosedXML.Excel;

namespace AzureSpreadsheetParser.Spreadsheet;

public class EnvironmentPage
{
    private const int TitleIndex = 2;

    public string Name { get; set; }
    public List<EnvironmentRow> Rows { get; set; }

    public EnvironmentPage(IXLWorksheet worksheet)
    {
        var index = new EnvironmentRowIndex(worksheet);

        Name = worksheet.Name;
        Rows = worksheet.RowsUsed().Skip(TitleIndex).Select(row => new EnvironmentRow(row, index)).ToList();
    }

    public class EnvironmentRowIndex
    {
        public int Tool { get; set; }
        public int Folder { get; set; }
        public int Solution { get; set; }
        public int DevOpsRepoName { get; set; }
        public int Pipeline { get; set; }
        public int Release { get; set; }
        public int KeyVault { get; set; }
        public int AppInsights { get; set; }
        public int ApiAppService { get; set; }
        public int WebAppService { get; set; }
        public int HandlersAppService { get; set; }
        public int FailedMessageHandlersAppService { get; set; }
        public int FunctionApp { get; set; }
        public int SqlServer { get; set; }
        public int SqlDatabase { get; set; }
        public int Storage { get; set; }

        public EnvironmentRowIndex(IXLWorksheet worksheet)
        {
            var titleRow = worksheet.Row(TitleIndex).CellsUsed();

            IXLCell cell = titleRow.First();
            string title;
            for (; !string.IsNullOrWhiteSpace(title = cell.GetString()); cell = cell.CellRight())
            {
                if (string.IsNullOrWhiteSpace(title))
                    continue;

                // TODO: Clean up
                else if (title == "Tool")
                    Tool = cell.Address.ColumnNumber;
                else if (title == "Folder")
                    Folder = cell.Address.ColumnNumber;
                else if (title == "Solution")
                    Solution = cell.Address.ColumnNumber;
                else if (title == "Dev Ops Repo Name")
                    DevOpsRepoName = cell.Address.ColumnNumber;
                else if (title == "Pipeline")
                    Pipeline = cell.Address.ColumnNumber;
                else if (title == "Release")
                    Release = cell.Address.ColumnNumber;
                else if (title == "Key Vault")
                    KeyVault = cell.Address.ColumnNumber;
                else if (title == "App Insights")
                    AppInsights = cell.Address.ColumnNumber;
                else if (title == "API App Service")
                    ApiAppService = cell.Address.ColumnNumber;
                else if (title == "Web App Service")
                    WebAppService = cell.Address.ColumnNumber;
                else if (title == "Handlers App Service")
                    HandlersAppService = cell.Address.ColumnNumber;
                else if (title == "FMP App Service")
                    FailedMessageHandlersAppService = cell.Address.ColumnNumber;
                else if (title == "Function App")
                    FunctionApp = cell.Address.ColumnNumber;
                else if (title == "SQL Server")
                    SqlServer = cell.Address.ColumnNumber;
                else if (title == "SQL Database")
                    SqlDatabase = cell.Address.ColumnNumber;
                else if (title == "Storage")
                    Storage = cell.Address.ColumnNumber;
            }

            if (Tool == default)
                throw ToolNotFound("Tool");
            if (Folder == default)
                throw ToolNotFound("Folder");
            if (Solution == default)
                throw ToolNotFound("Solution");
            if (DevOpsRepoName == default)
                throw ToolNotFound("DevOpsRepoName");
            if (Pipeline == default)
                throw ToolNotFound("Pipeline");
            if (Release == default)
                throw ToolNotFound("Release");
            if (KeyVault == default)
                throw ToolNotFound("KeyVault");
            if (AppInsights == default)
                throw ToolNotFound("AppInsights");
            if (ApiAppService == default)
                throw ToolNotFound("ApiAppService");
            if (WebAppService == default)
                throw ToolNotFound("WebAppService");
            if (HandlersAppService == default)
                throw ToolNotFound("HandlersAppService");
            if (FailedMessageHandlersAppService == default)
                throw ToolNotFound("FailedMessageHandlersAppService");
            if (FunctionApp == default)
                throw ToolNotFound("FunctionApp");
            if (SqlServer == default)
                throw ToolNotFound("SqlServer");
            if (SqlDatabase == default)
                throw ToolNotFound("SqlDatabase");
            if (Storage == default)
                throw ToolNotFound("Storage");

            FormatException ToolNotFound(string toolName) => new FormatException($"Worksheet {worksheet.Name} does not implement column {toolName}.");
        }
    }
}