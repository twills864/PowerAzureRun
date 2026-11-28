using Newtonsoft.Json;
using PowerAzureRun.Shared.Util;
using System.Diagnostics;

namespace PowerAzureRun.AzureConfigParser.Models.StringSuites;

[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
public class DevOpsPipelineStringSuite
{
    [JsonProperty("______Dev (Gated)"), JsonConverter(typeof(LinkCoupler.CoupledStringConverter))]
    public string? Dev_Gated { get; set; }
    [JsonProperty("__________QA (CI)"), JsonConverter(typeof(LinkCoupler.CoupledStringConverter))]
    public string? QA_CI { get; set; }
    [JsonProperty("UT/Prod (Release)"), JsonConverter(typeof(LinkCoupler.CoupledStringConverter))]
    public string? UT_Prod_Release { get; set; }
    public override string ToString() => $"{_Parent.RepoName} Pipelines ({AllEnvironmentStrings().Count(x => x is not null)})";

    public IEnumerable<PortalString?> AllEnvironmentStrings()
    {
        yield return Dev_Gated;
        yield return QA_CI;
        yield return UT_Prod_Release;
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
                (Dev_Gated, "Dev (Gated)"),
                (QA_CI, "QA (CI)"),
                (UT_Prod_Release, "UT/Prod (Release)"),
            }
            .Where(tuple => tuple.environment != null)
            .Select(tuple => tuple.name.Bold());
        string apps = notNullNames.Any() ? string.Join("/", notNullNames) : "<None>".Italic()!;
        return $"{{{_Parent} - {apps}}}";
    }
    #endregion // Debugger Display
}