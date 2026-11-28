using Newtonsoft.Json;
using PowerAzureRun.Shared.Util;
using System.Diagnostics;

namespace PowerAzureRun.AzureConfigParser.Models.StringSuites;

[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
public class PortalStringSuite
{
    [JsonProperty("_Dev")]
    public PortalString? Dev { get; set; }
    [JsonProperty("__QA")]
    public PortalString? QA { get; set; }
    [JsonProperty("__UT")]
    public PortalString? UT { get; set; }
    public PortalString? Prod { get; set; }
    public override string ToString() => NonNullEnvironmentStrings()?.FirstOrDefault()?.FriendlyName ?? "<None>";

    public IEnumerable<PortalString?> AllEnvironmentStrings()
    {
        yield return Dev;
        yield return QA;
        yield return UT;
        yield return Prod;
    }
    public IEnumerable<PortalString> NonNullEnvironmentStrings() => AllEnvironmentStrings()!.Where(x => x is not null)!;
    public IEnumerable<string> AllUrls() => AllEnvironmentStrings().Select(x => x?.Url).Where(x => x is not null)!;

    [JsonIgnore]
    private ToolSuite _Root { get; set; } = null!;
    public void FillRoot(ToolSuite root)
    {
        _Root = root;
    }


    #region Debugger Display
    private string GetDebuggerDisplay()
    {
        var env = AllEnvironmentStrings()
            .Where(x => x is not null)
            .FirstOrDefault();

        if (env == default)
            return "<None>";

        string name;
        if (env.ResourceName.Contains("-"))
            name = env.ResourceName.SubstringAfter("-");
        else
        {
            int startIndex;
            if (env.ResourceName.StartsWith("dev"))
                startIndex = 3;
            else if (env.ResourceName.StartsWith("qa"))
                startIndex = 2;
            else if (env.ResourceName.StartsWith("ut"))
                startIndex = 2;
            else if (env.ResourceName.StartsWith("prod"))
                startIndex = 4;
            else
                return env.ResourceName;
            name = env.ResourceName.Substring(startIndex);
        }

        return $"{{{_Root.ToolName} - {name.Bold()}}}";

        //var notNull = new (PortalString? environment, string name)[]
        //    {
        //        (Dev, "Dev"),
        //        (QA, "QA"),
        //        (UT, "UT"),
        //        (Prod, "Prod")
        //    }
        //    .Where(x => x.environment is not null)
        //    .Select(x => x.name.Bold());
        //string envs = notNull.Any() ? string.Join("/", notNull) : "<None>".Italic();
        //return $"{{{_Root.ToolName} - {envs}}}";
    }
    #endregion // Debugger Display
}