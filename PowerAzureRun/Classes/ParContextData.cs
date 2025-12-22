using System.Diagnostics;

namespace Community.PowerToys.Run.Plugin.PowerAzureRun.Classes;

/// <summary>
/// Coming soon :)
/// </summary>
[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
[Obsolete("Coming soon :)", false)]
public class ParContextData
{
    /// <summary>
    /// Coming soon :)
    /// </summary>
    public ParContextData() { }

    private string Todo => "Coming soon :)";

    private string GetDebuggerDisplay() => Todo;
}
