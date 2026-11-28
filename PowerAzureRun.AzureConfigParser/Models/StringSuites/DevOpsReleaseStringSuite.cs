using Newtonsoft.Json;
using PowerAzureRun.Shared.Util;
using System.Diagnostics;

namespace PowerAzureRun.AzureConfigParser.Models.StringSuites;

[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
public class DevOpsReleaseStringSuite
{
    [JsonProperty("____Dev"), JsonConverter(typeof(LinkCoupler.CoupledStringConverter))]
    public string? Dev { get; set; }
    [JsonProperty("_____QA"), JsonConverter(typeof(LinkCoupler.CoupledStringConverter))]
    public string? QA { get; set; }
    [JsonProperty("UT/Prod"), JsonConverter(typeof(LinkCoupler.CoupledStringConverter))]
    public string? UT_Prod { get; set; }
    public override string ToString() => $"{_Parent.RepoName} Pipelines ({AllEnvironmentStrings().Count(x => x is not null)})";

    public IEnumerable<PortalString?> AllEnvironmentStrings()
    {
        yield return Dev;
        yield return QA;
        yield return UT_Prod;
    }
    public IEnumerable<string> AllUrls() => AllEnvironmentStrings().Select(x => x?.Url).Where(x => x is not null)!;

    [JsonIgnore]
    private DevOpsSuite _Parent { get; set; } = null!;
    public void FillRoot(DevOpsSuite parent)
    {
        _Parent = parent;
    }


    #region Debugger Display
    private string GetDebuggerDisplay()
    {
        var notNullNames = new (string? environment, string name)[]
            {
                (Dev, "Dev"),
                (QA, "QA"),
                (UT_Prod, "UT/Prod"),
            }
            .Where(tuple => tuple.environment != null)
            .Select(tuple => tuple.name.Bold());
        string apps = notNullNames.Any() ? string.Join("/", notNullNames) : "<None>".Italic()!;
        return $"{{{_Parent} - {apps}}}";
    }
    #endregion // Debugger Display
}