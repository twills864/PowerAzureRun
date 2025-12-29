using AzureSpreadsheetParser.Spreadsheet;
using System.Diagnostics;

namespace AzureSpreadsheetParser.Models;

[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
public class ToolSuite
{
    /// <summary>
    /// <example><code>MyTool</code></example>
    /// </summary>
    public required string ToolName { get; set; }
    public string ToolNameSearch => ToolName.ToLowerInvariant().Replace(" ", "");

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

    public ToolSuite(){ }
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

