using Newtonsoft.Json;
using PowerAzureRun.AzureConfigParser.Models.StringSuites;
using PowerAzureRun.Shared.Util;
using System.Diagnostics;

namespace PowerAzureRun.AzureConfigParser.Models;

[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
public class LinkSuite : Dictionary<string, PortalStringSuite>
{
    /// <summary>
    /// <example><code>MyTool</code></example>
    /// </summary>
    [JsonIgnore]
    public string ToolName => _Root.ToolName;

    public IEnumerable<PortalStringSuite> GetNonNullLinks() => Values.Where(x => x is not null);

    [JsonIgnore]
    public ToolSuite _Root { get; set; } = null!;
    public void FillRoot(ToolSuite root)
    {
        _Root = root;

        foreach (PortalStringSuite link in GetNonNullLinks())
            link!.FillRoot(root);
    }


    #region DebuggerDisplay
    private string GetDebuggerDisplay() => $"{{{_toolName}-...}}";
    [JsonIgnore] public string _toolName => ExampleResourceName.SubstringBeforeLast("-") ?? ToolName;
    [JsonIgnore] private string ExampleResourceName => GetNonNullLinks()
        .SelectMany(portalStringSuite => portalStringSuite!.AllEnvironmentStrings())
        .Select(portalStrings => portalStrings?.ResourceName)
        .Where(name => name is not null)
        .FirstOrDefault("<None>")!;
    #endregion // DebuggerDisplay
}
