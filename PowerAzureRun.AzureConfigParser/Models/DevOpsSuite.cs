using Newtonsoft.Json;
using PowerAzureRun.AzureConfigParser.Models.StringSuites;
using PowerAzureRun.Shared.Util;
using System.Diagnostics;
using static PowerAzureRun.AzureConfigParser.AzureConfig;

namespace PowerAzureRun.AzureConfigParser.Models;

[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
public class DevOpsSuite
{
    /// <summary>
    /// <example><code>MyTool</code></example>
    /// </summary>
    public required string RepoName { get; set; }


    [JsonIgnore] public string Repo => $"https://dev.azure.com/{DevOpsRepoOrganizationName}/{DevOpsRepoProjectName}/_git/{RepoName}";
    [JsonIgnore] public string Commits => $"https://dev.azure.com/{DevOpsRepoOrganizationName}/{DevOpsRepoProjectName}/_git/{RepoName}/commits";
    [JsonIgnore] public string Pushes => $"https://dev.azure.com/{DevOpsRepoOrganizationName}/{DevOpsRepoProjectName}/_git/{RepoName}/pushes?itemVersion=GBintegration";
    [JsonIgnore] public string Branches => $"https://dev.azure.com/{DevOpsRepoOrganizationName}/{DevOpsRepoProjectName}/_git/{RepoName}/branches";
    [JsonIgnore] public string Tags => $"https://dev.azure.com/{DevOpsRepoOrganizationName}/{DevOpsRepoProjectName}/_git/{RepoName}/tags";
    [JsonIgnore] public string PullRequests => $"https://dev.azure.com/{DevOpsRepoOrganizationName}/{DevOpsRepoProjectName}/_git/{RepoName}/pullrequests?_a=mine";

    /// <summary>
    /// <example><code>https://dev.azure.com/myorganization/MyProject/_build?definitionId=123</code></example>
    /// </summary>
    public DevOpsPipelineStringSuite? Pipelines { get; set; }

    /// <summary>
    /// <example><code>https://dev.azure.com/myorganization/MyProject/_release?_a=releases&amp;view=mine&amp;definitionId=123</code></example>
    /// </summary>
    public DevOpsReleaseStringSuite? Releases { get; set; }

    [JsonIgnore]
    public ToolSuite _Root { get; set; } = null!;
    public void FillRoot(ToolSuite root)
    {
        _Root = root;

        Pipelines?.FillRoot(this);
        Releases?.FillRoot(this);
    }
    private string GetDebuggerDisplay()
    {
        return $"{{{RepoName} - {"DevOps".Bold()}}}";
    }
}
