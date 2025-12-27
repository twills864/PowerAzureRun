using PowerAzureRun.Shared.Util;
using System.Diagnostics;

namespace AzureSpreadsheetParser.Models;

[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
public class PortalSuite
{
    /// <summary>
    /// <example><code>MyTool</code></example>
    /// </summary>
    public required string ToolName { get; set; }

    public PortalEnvironmentSuite? Dev { get; set; }
    public PortalEnvironmentSuite? QA { get; set; }
    public PortalEnvironmentSuite? UT { get; set; }
    public PortalEnvironmentSuite? Prod { get; set; }

    public ToolSuite _Root { get; set; }

    public void FillRoot(ToolSuite root)
    {
        _Root = root;

        Dev?.FillRoot(root, this);
        QA?.FillRoot(root, this);
        UT?.FillRoot(root, this);
        Prod?.FillRoot(root, this);
    }

    public IEnumerable<PortalEnvironmentSuite?> AllEnvironmentSuites()
    {
        yield return Dev;
        yield return QA;
        yield return UT;
        yield return Prod;
    }

    private string GetDebuggerDisplay()
    {
        var notNull = AllEnvironmentSuites()
                        .Where(x => x is not null)
                        .Select(x => x!.EnvironmentName.Bold());
        string envs = notNull.Any() ? string.Join("/", notNull) : "<None>".Italic();
        return $"{{{_Root.ToolName} - {envs}}}";
    }
}
