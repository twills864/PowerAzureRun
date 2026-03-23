using AzureConfigParser;
using Community.PowerToys.Run.Plugin.PowerAzureRun.Classes;
using Community.PowerToys.Run.Plugin.PowerAzureRun.Properties;
using ManagedCommon;
using Microsoft.PowerToys.Settings.UI.Library;
using System.Windows.Controls;
using Wox.Plugin;

namespace Community.PowerToys.Run.Plugin.PowerAzureRun
{
    /// <summary>
    /// Main class of this plugin that implement all used interfaces.
    /// <para></para>
    /// Per the <see href="https://github.com/microsoft/PowerToys/blob/main/doc/devdocs/modules/launcher/new-plugin-checklist.md">New Plugin Checklist</see>, "Do not use plugin name or PowerToys as prefixes for entities inside of the plugin project".
    /// </summary>
    public partial class ParPlugin : IPlugin, IPluginI18n, IContextMenu, ISettingProvider, IReloadable, IDisposable //, IDelayedExecutionPlugin
    {
        public static ParPlugin Instance { get; private set; } = null!;
        private static AutoCompleteHelper AutoComplete { get; set; } = null!;

        private const string MySetting = nameof(MySetting);
        private bool _MySetting; // current value of the setting

        private PluginInitContext _context = null!;
        public string IconPath { get; private set; } = null!;
        private bool _disposed;

        public ParPlugin()
        {
            Instance = this;
            AutoComplete = AutoCompleteHelper.LoadFromConfig();
            AzureConfig.RegisterPluginReloadAction(() => AutoComplete = AutoCompleteHelper.LoadFromConfig());
        }

        private static readonly Lock TestLock = new();
        public static ParPlugin InitForUnitTests()
        {
            lock(TestLock)
            {
                Instance ??= new ParPlugin();
                return Instance;
            }
        }

        /// <summary>
        /// Name of the plugin.
        /// </summary>
        public string Name => Resources.plugin_name;

        /// <summary>
        /// Description of the plugin.
        /// </summary>
        public string Description => Resources.plugin_description;

        /// <summary>
        /// ID of the plugin.
        /// </summary>
        public static string PluginID => "5299254135794c3b9974f835f86a50ac";
        //public static string PluginID => "52992541-3579-4c3b-9974-f835f86a50ac";

        public static PluginMetadata PluginMetadata => Instance._context.CurrentPluginMetadata;
        public static string PluginMetadataActionKeyword => Instance._context?.CurrentPluginMetadata.ActionKeyword ?? ""; // Necessary for dev desting

        /// <summary>
        /// Additional options for the plugin.
        /// </summary>
        public IEnumerable<PluginAdditionalOption> AdditionalOptions => new List<PluginAdditionalOption>()
        {
            new PluginAdditionalOption()
            {
                PluginOptionType= PluginAdditionalOption.AdditionalOptionType.Checkbox,
                Key = MySetting,
                DisplayLabel = Resources.plugin_setting,
            },
            //new()
            //{
            //    Key = nameof(CountSpaces),
            //    DisplayLabel = "Count spaces",
            //    DisplayDescription = "Count spaces as characters",
            //    PluginOptionType = PluginAdditionalOption.AdditionalOptionType.Checkbox,
            //    Value = CountSpaces,
            //}
        };

        /// <summary>
        /// Updates settings.
        /// </summary>
        /// <param name="settings">The plugin settings.</param>
        public void UpdateSettings(PowerLauncherPluginSettings settings)
        {
            _MySetting = settings?.AdditionalOptions?.FirstOrDefault(x => x.Key == MySetting)?.Value ?? false;
        }

        /// <summary>
        /// Initialize the plugin with the given <see cref="PluginInitContext"/>.
        /// </summary>
        /// <param name="context">The <see cref="PluginInitContext"/> for this plugin.</param>
        public void Init(PluginInitContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _context.API.ThemeChanged += OnThemeChanged;
            UpdateIconPath(_context.API.GetCurrentTheme());
        }

        public string GetTranslatedPluginTitle()
        {
            return Resources.plugin_name;
        }

        public string GetTranslatedPluginDescription()
        {
            return Resources.plugin_description;
        }

        private void OnThemeChanged(Theme oldTheme, Theme newTheme)
        {
            UpdateIconPath(newTheme);
        }

        private void UpdateIconPath(Theme theme)
        {
            if (theme == Theme.Light || theme == Theme.HighContrastWhite)
            {
                IconPath = "Images/PowerAzureRun.light.png";
            }
            else
            {
                IconPath = "Images/PowerAzureRun.dark.png";
            }
        }

        /// <summary>
        /// Creates setting panel.
        /// </summary>
        /// <returns>The control.</returns>
        /// <exception cref="NotImplementedException">method is not implemented.</exception>
        public Control CreateSettingPanel()
        {
            throw new NotImplementedException();
        }

        public void ReloadData()
        {
            if (_context is null)
            {
                return;
            }

            UpdateIconPath(_context.API.GetCurrentTheme());
        }


        /// <inheritdoc/>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Wrapper method for <see cref="Dispose()"/> that dispose additional objects and events form the plugin itself.
        /// </summary>
        /// <param name="disposing">Indicate that the plugin is disposed.</param>
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed && disposing)
            {
                if (_context != null && _context.API != null)
                {
                    _context.API.ThemeChanged -= OnThemeChanged;
                }

                _disposed = true;
            }
        }
    }
}
