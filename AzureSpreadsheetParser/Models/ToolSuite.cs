using AzureSpreadsheetParser.Spreadsheet;
using System.Diagnostics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AzureSpreadsheetParser.Models;

[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
public class ToolSuite
{
    /// <summary>
    /// <example><code>MyTool</code></example>
    /// </summary>
    public required string ToolName { get; set; }

    // Local

    /// <summary>
    /// <example><code>C:/Users/me/source/repos/MyTool/MyOrg.MyProject.MyTool</code></example>
    /// </summary>
    public string Folder { get; set; }

    /// <summary>
    /// <example><code>C:/Users/me/source/repos/MyTool/MyOrg.MyProject.MyTool/MyOrg.MyProject.MyTool.sln</code></example>
    /// </summary>
    public string Solution { get; set; }

    public DevOpsSuite DevOps { get; set; }
    public PortalSuite Portal { get; set; }

    public ToolSuite() { }
    public ToolSuite(EnvironmentRow row)
    {
        Folder = row.Folder;
        Solution = row.Solution;

        DevOps = new DevOpsSuite()
        {
            RepoName = row.DevOpsRepoName,

            Pipeline = row.Pipeline,
            Release = row.Release
        };

        Portal = new PortalSuite()
        {
            ToolName = row.Tool,

            Dev = new PortalEnvironmentSuite()
            {
                EnvironmentName = "Dev",

                KeyVault = row.KeyVault,
                AppInsights = row.AppInsights,

                Apps = new PortalEnvironmentSuite.AppSuite()
                {
                    Api = row.ApiAppService,
                    Web = row.WebAppService,
                    Handlers = row.HandlersAppService,
                    FailedMessageHandlers = row.FailedMessageHandlersAppService,
                    Functions = row.FunctionApp,
                },

                SqlServer = row.SqlServer,
                SqlDatabase = row.SqlDatabase,
                Storage = row.Storage,
            }
        };
    }

    public void FillRoot()
    {
        DevOps.FillRoot(this);
        Portal.FillRoot(this);

    }
    private string GetDebuggerDisplay()
    {
        return $"{{{ToolName}}}";
    }
}

