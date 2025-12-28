//#define DEBUGRESULTS

using PowerAzureRun.Shared.Extensions;
using System.Diagnostics;
using System.Text.Json;
using System.Windows;

using Wox.Plugin;

namespace Community.PowerToys.Run.Plugin.PowerAzureRun
{
    public partial class ParPlugin : IPlugin, IContextMenu //, IDelayedExecutionPlugin
    {
        /// <summary>
        /// Return a filtered list, based on the given query.
        /// </summary>
        /// <param name="query">The query to filter the list.</param>
        /// <returns>A filtered list, can be empty when nothing was found.</returns>
        public List<Result> Query(Query query) => Query(query, false);

        /// <summary>
        /// Return a filtered list, based on the given query.
        /// </summary>
        /// <param name="query">The query to filter the list.</param>
        /// <returns>A filtered list, can be empty when nothing was found.</returns>
        public List<Result> Query(Query query, bool delayedExecution)
        {
            ArgumentNullException.ThrowIfNull(query);

            var results = new List<Result>();

            __LoadDebugResults(results, query, delayedExecution);

            LoadInstantResults(results, query);

            if (delayedExecution)
                LoadDelayedResults(results, query);

            return results;
        }

        private void LoadInstantResults(List<Result> results, Query query)
        {
            if (query.ActionKeyword == ParPlugin.PluginMetadataActionKeyword && string.IsNullOrEmpty(query.Search))
            {
                results.Add(new Result
                {
                    Title = ParPlugin.PluginMetadata.Name,
                    SubTitle = $"EX: dev qa keyvault api MyApp",
                    QueryTextDisplay = "dev",

                    ToolTipData = new ToolTipData("PowerAzureRun", "Type to get Azure-related suggestions."),

                    Action = c => false,
                }.FillBoilerplate());

                return;
            }

            var found = AutoComplete.Complete(query);

            foreach (string search in found)
            {
                string title = query.ToTitle(search);
                results.Add(new Result
                {
                    Title = title,
                    QueryTextDisplay = title,
                }.FillBoilerplate().HighlightTitle_Last(search));
            }
        }

        [Obsolete("Attempting to remove IDelayedExecutionPlugin")]
        private void LoadDelayedResults(List<Result> results, Query query)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Return a list context menu entries for a given <see cref="Wox.Plugin.Result"/> (shown at the right side of the result).
        /// </summary>
        /// <param name="selectedResult">The <see cref="Wox.Plugin.Result"/> for the list with context menu entries.</param>
        /// <returns>A list context menu entries.</returns>
        public List<ContextMenuResult>? LoadContextMenus(Result selectedResult)
        {
            var results = new List<ContextMenuResult>();

            __LoadDebugContextMenus(results);

            return results;
        }

        private string Serialize(object o) => JsonSerializer.Serialize(o, new JsonSerializerOptions { WriteIndented = true });


        #region Debug

        [Conditional("DEBUG")]
        private void __LoadDebugResults(List<Result> results, Query query, bool delayedExecution)
        {
#if !DEBUGRESULTS
            return;
#endif
            results.Add(new Result
            {
                Title = $"Instant! {this.Name}",
                SubTitle = "SubTitle",
                QueryTextDisplay = "QueryTextDisplay",
                TitleHighlightData = new List<int>() { 0, 1, 2, 3, 4, 5, 6, 7 }, // Highlight "Instant!"
                ToolTipData = new ToolTipData("ToolTipData.Title", "ToolTipData.Text"),

                Action = (ActionContext _context) =>
                {
                    MessageBox.Show($"Hello, world :)\r\n\r\n{Serialize(_context.SpecialKeyState)}");
                    bool closeOnSelect = true;
                    return closeOnSelect;
                },
            }.FillBoilerplate());

            var animatedResult_NoBoilerplate = new Result()
            {
                Title = $"Animated {this.Name}",
                SubTitle = "Please use this responsibly 🤦",
                Icon = RandomImageSourceFactory.CreateRandomAnimatedPixels,
            };
            results.Add(animatedResult_NoBoilerplate);

            if (!delayedExecution)
                return;


            results.Add(
                new Result()
                {
                    Title = "Delayed!",
                }.FillBoilerplate()
            );

            var infoResult = new Result()
            {
                Title = "Show info",
                SubTitle = "Show detailed info about the query object",
            }.FillBoilerplate();
            infoResult.Action = (ActionContext context) =>
            {
                Dictionary<string, object> queryValues = new();
                void add(object value, string key)
                {
                    if (value is not Func<string> func)
                    {
                        queryValues.Add(key, value);
                        return;
                    }
                    string add;
                    try { add = func(); }
                    catch (Exception ex) { add = $"{ex.Message}"; }
                    queryValues.Add(key, add);
                }

                add(query.Search, "query.search");
                add(() => query.FirstSearch, "query.FirstSearch");
                add(query.RawQuery, "query.RawQuery");
                add(query.ActionKeyword, "query.ActionKeyword");
                add(query.RawUserQuery, "query.RawUserQuery");
                add(() => query.SecondSearch, "query.SecondSearch");
                add(query.SecondToEndSearch, "query.SecondToEndSearch");
                add(string.Join(", ", query.Terms), "query.Terms");
                add(() => query.ThirdSearch, "query.ThirdSearch");
                add(query.WeightBoost, "query.WeightBoost");

                MessageBox.Show(Serialize(new { infoResult, queryValues }));

                return true;
            };

            results.Add(infoResult);

            // empty query
            if (query.IsNullOrEmpty())
            {
                results.Add(new Result
                {
                    Title = $"{Name} - Empty",
                    SubTitle = Description,
                    QueryTextDisplay = string.Empty,
                    IcoPath = IconPath,
                    Action = action =>
                    {
                        return true;
                    },
                });
            }
        }

        [Conditional("DEBUG")]
        private void __LoadDebugContextMenus(List<ContextMenuResult> selectedResults)
        {
#if !DEBUGRESULTS
            return;
#endif
            selectedResults.AddRange(
                new ContextMenuResult()
                {
                    Title = "Happy",
                    Glyph = "🙂",
                },
                new ContextMenuResult()
                {
                    Title = "Dev",
                    Glyph = "Dev",
                },
                new ContextMenuResult()
                {
                    //PluginName = "ContextMenuResult.PluginName",
                    Title = "ContextMenuResult.Title",
                    Glyph = "\uE734", // Symbol: Favorite Star
                    FontFamily = "Segoe Fluent Icons,Segoe MDL2 Assets",
                    Action = (ActionContext _context) =>
                    {
                        MessageBox.Show("Hello, world :) CONTEXT MENU");
                        return true;
                    }
                }
            );
        }
#endregion
    }
}
