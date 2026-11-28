#nullable disable

#if !BUILDING
global using Result = Community.PowerToys.Run.Plugin.PowerAzureRun.DesignTimeResult;
#else
global using Result = Wox.Plugin.Result;
#endif

using System.Text.Json.Serialization;
using System.Windows;
using Wox.Plugin;

namespace Community.PowerToys.Run.Plugin.PowerAzureRun;

/// <summary>
/// <see cref="Wox.Plugin.Result"/> contains a lot of bloat for what this plugin is trying to do.<br/>
/// This proxy class hides irrelevant properties while coding, and adds useful summary comments.<br/>
/// <i>(I'm aware that this practice is <b>wildly</b> unethical.)</i>
/// </summary>
public class DesignTimeResult
{
    public string Title { get; set; }
    public string SubTitle { get; set; }

    public string Glyph { get; set; }
    public string FontFamily { get; set; }


    public ToolTipData ToolTipData { get; set; }

    [Obsolete("Warning: ToolTipData.set() sets this to Visible by default.")]
    public Visibility ToolTipVisibility { get; set; }


    /// <summary>
    /// Gets or sets the text that will get displayed in the Search text box, when this item is selected in the result list.
    /// </summary>
    public string QueryTextDisplay { get; set; }


    public string IcoPath { get; set; }
    public Wox.Plugin.Result.IconDelegate Icon { get; set; }

    /// <summary>
    /// Gets or sets the result action.
    /// Return <c>true</c> to hide PowerToys Run after the result has been selected.
    /// </summary>
    [JsonIgnore]
    public Func<ActionContext, bool> Action { get; set; }

    //public int Score { get; set; }

    //public int SelectedCount { get; set; }

    //public DateTime LastSelected { get; set; } = DateTime.MinValue;

    public DesignTimeResult(IList<int> titleHighlightData = null, IList<int> subTitleHighlightData = null)
    {
        TitleHighlightData = titleHighlightData;
    }

    /// <summary>
    /// Gets or sets a list of indexes for the characters to be highlighted in Title
    /// </summary>
    public IList<int> TitleHighlightData { get; set; }

    /// <summary>
    /// Gets or sets additional data associate with this result
    /// </summary>
    public object ContextData { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether usage based sorting should be applied to this result.
    /// </summary>
    public bool DisableUsageBasedScoring { get; set; }


    public static implicit operator Wox.Plugin.Result(DesignTimeResult s) => default;
    public static implicit operator DesignTimeResult(Wox.Plugin.Result r) => default;
}


#if !BUILDING
public partial class ParPlugin : IPlugin, IContextMenu //, IDelayedExecutionPlugin
{
    List<Wox.Plugin.Result> IPlugin.Query(Wox.Plugin.Query query) => default;
    //List<Wox.Plugin.Result> IDelayedExecutionPlugin.Query(Wox.Plugin.Query query, bool delayedExecution) => default;
    List<ContextMenuResult> IContextMenu.LoadContextMenus(Wox.Plugin.Result selectedResult) => default;
}
#endif
