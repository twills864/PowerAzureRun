using PowerAzureRun.Shared.Util;
using System.Diagnostics;
using static AzureSpreadsheetParser.Configuration;

namespace AzureSpreadsheetParser.Models;

[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
public class DevOpsSuite
{
    /// <summary>
    /// <example><code>MyTool</code></example>
    /// </summary>
    public required string RepoName { get; set; }

    public string Repo => $"https://dev.azure.com/{RepoOrganizationName}/{RepoProjectName}/_git/{RepoName}";
    public string Commits => $"https://dev.azure.com/{RepoOrganizationName}/{RepoProjectName}/_git/{RepoName}/commits";
    public string Pushes => $"https://dev.azure.com/{RepoOrganizationName}/{RepoProjectName}/_git/{RepoName}/pushes?itemVersion=GBintegration";
    public string Branches => $"https://dev.azure.com/{RepoOrganizationName}/{RepoProjectName}/_git/{RepoName}/branches";
    public string Tags => $"https://dev.azure.com/{RepoOrganizationName}/{RepoProjectName}/_git/{RepoName}/tags";
    public string PullRequests => $"https://dev.azure.com/{RepoOrganizationName}/{RepoProjectName}/_git/{RepoName}/pullrequests?_a=mine";

    /// <summary>
    /// <example><code>https://dev.azure.com/myorganization/MyProject/_release?_a=releases&amp;view=mine&amp;definitionId=123</code></example>
    /// </summary>
    public string Pipeline { get; set; }

    /// <summary>
    /// <example><code>https://dev.azure.com/myorganization/MyProject/_release?_a=releases&amp;view=mine&amp;definitionId=123</code></example>
    /// </summary>
    public string Release { get; set; }

    public ToolSuite _Root { get; set; }
    public void FillRoot(ToolSuite root)
    {
        _Root = root;
    }
    private string GetDebuggerDisplay()
    {
        return $"{{{RepoName} - {"DevOps".Bold()}}}";
    }
}
