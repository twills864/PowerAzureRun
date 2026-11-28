using Newtonsoft.Json;
using PowerAzureRun.AzureConfigParser.Models;
using PowerAzureRun.Shared.Extensions;
using System.Diagnostics;
using System.IO;
using System.Windows;

namespace PowerAzureRun.AzureConfigParser;

public static class AzureConfig
{
    /// <summary>
    /// <example><code>myorganization</code></example>
    /// </summary>
    public static string DevOpsRepoOrganizationName => Instance.DevOpsRepoOrganizationName;

    /// <summary>
    /// <example><code>MyProject</code></example>
    /// </summary>
    public static string DevOpsRepoProjectName => Instance.DevOpsRepoProjectName;

    // TODO: Make configurable, add Firefox option
    public static string ChromePath => @"C:\Program Files\Google\Chrome\Application\chrome.exe";

    /// <summary>
    /// How long to wait between opening each next Visual Studio solution, in milliseconds.<br/>
    /// A value of at least ~5000 is recommended to allow VS enough time to load the solutions
    /// and place them in the Windows task bar in order.
    /// </summary>
    public static int SlnDelayMs => Instance.SlnDelayMs;

    /// <summary>
    /// How long to wait between opening each next URL link, in milliseconds.<br/>
    /// Set to 0 for no delay.
    /// </summary>
    public static int UrlDelayMs => Instance.UrlDelayMs;


    public static List<ToolSuite> ToolSuites => Instance.ToolSuites;

    /// <summary>
    /// A set of registered cloud computing services, etc. to open with a given tool.<br/>
    /// Ex: ["AppInsights", "KeyVault", ...]
    /// </summary>
    private static readonly HashSet<string> RegisteredLinkKeys = new(StringComparer.OrdinalIgnoreCase);
    public static IEnumerable<string> GetRegisteredLinkKeys() => RegisteredLinkKeys;
    public static bool AddLinkKey(string appName) => RegisteredLinkKeys.Add(appName);
    public static bool IsLinkKey(string term) => RegisteredLinkKeys.Contains(term);
  


    private class Config
    {
        /// <summary>
        /// <example><code>myorganization</code></example>
        /// </summary>
        public string DevOpsRepoOrganizationName { get; set; } = "myorganization";

        /// <summary>
        /// <example><code>MyProject</code></example>
        /// </summary>
        public string DevOpsRepoProjectName { get; set; } = "MyProject";

        /// <summary>
        /// How long to wait between opening each next Visual Studio solution, in milliseconds.<br/>
        /// A value of at least ~5000 is recommended to allow VS enough time to load the solutions
        /// and place them in the Windows task bar in order.
        /// </summary>
        public int SlnDelayMs { get; set; } = 5_000;

        /// <summary>
        /// How long to wait between opening each next URL link, in milliseconds.<br/>
        /// Set to 0 for no delay.
        /// </summary>
        public int UrlDelayMs { get; set; } = 0;

        public List<ToolSuite> ToolSuites { get; private set; } = [];

        public void RemoveDisabledToolSuites()
        {
            ToolSuites = [.. ToolSuites.Where(x => x.IsEnabled)];
        }

        public void RegisterApps()
        {
            RegisteredLinkKeys.Clear();
            RegisteredLinkKeys.AddRange(ToolSuites.SelectMany(x => x.Links.Keys).Where(x => x != null));
        }
    }

    private static Config Instance
    {
        get
        {
            try
            {
                return _bootstrap ?? _instance.Value;
            }
            catch (Exception ex)
            {
                var temp = System.IO.Path.GetTempFileName();
                File.WriteAllText(temp, $"{ex.Message}\r\n\r\n{ex.StackTrace}");
                var startInfo = new ProcessStartInfo("notepad++.exe")
                {
                    UseShellExecute = true,
                };
                startInfo.ArgumentList.Add(temp);
                Process.Start(startInfo);
                Thread.Sleep(5000);
                File.Delete(temp);
                throw;
            }
        }
    }

    private const string FileName = "!PowerAzureRunConfig.json";

    /// <summary>
    /// Gives the debugger a dummy variable while the actual load is taking place.<br/><br/>
    /// Motivation: When debugging the lazy load, the entire lazy load will throw an exception any time the debugger tries to access <c>AzureConfig.Instance</c>.<br/>
    /// This could happen when the user hovers over a generated property; when the IDE reads a value from the watch window; etc.<br/>
    /// </summary>
    private static Config? _bootstrap = null;
    private static Lazy<Config> _instance = new(() => LoadConfig(false));
    private static Config LoadConfig(bool shouldWelcomeMessageRunSync = false)
    {
        _bootstrap = new Config()
        {
            DevOpsRepoOrganizationName = "myorganization",
            DevOpsRepoProjectName = "MyOrganization",
        };
        try
        {
            LoadedConfigPath = GetConfigPath();
            return Parse(LoadedConfigPath, shouldWelcomeMessageRunSync);
        }
        finally
        {
            _bootstrap = null;
        }
    }
    public static void ReloadConfig()
    {
        var reloadedConfig = LoadConfig(true);
        _instance = new Lazy<Config>(() => reloadedConfig);

        foreach (var onReloadAction in OnReloadConfig)
            onReloadAction();
    }
    private static List<Action> OnReloadConfig { get; } = [];
    public static void RegisterPluginReloadAction(Action onReload) => OnReloadConfig.Add(onReload);

    public static string LoadedConfigPath { get; private set; } = null!;
    private static string GetConfigPath()
    {
        string currentDirPath = Directory.GetCurrentDirectory();
        string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        if (!currentDirPath.StartsWith(localAppData))
        {
            throw new Exception("PowerAzureRun is running from an unexpected directory.\r\n\r\n" +
                $"Expected: %LOCALAPPDATA% ({localAppData})\r\n" +
                $"Actual: {currentDirPath}"
            ).Show();
        }

        // PowerToys.exe runs from "%LOCALAPPDATA%\PowerToys";
        //    But plugins run from "%LOCALAPPDATA%\Microsoft\PowerToys\PowerToys Run\Plugins\PowerAzureRun"
        string configDirPath = $@"{localAppData}\Microsoft\PowerToys\PowerToys Run\Plugins\PowerAzureRun";
        string configPath = Path.Combine(configDirPath, FileName);

        if (!File.Exists(configPath))
            File.Create(configPath).Dispose();
        return configPath;
    }

    private static Config Parse(string path, bool shouldWelcomeMessageRunSync)
    {
        string text = File.ReadAllText(path);
        Config? config = JsonConvert.DeserializeObject<Config>(text);

        bool madeNew = config is null;
        config ??= new();

        if (config.ToolSuites.Any())
        {
            config.RemoveDisabledToolSuites();
            config.RegisterApps();
            return config!;
        }

        AddDebug(config); // Seed with MyTool for demonstration
        config.RegisterApps();

        string ser = JsonConvert.SerializeObject(config, Formatting.Indented);

        if (madeNew)
        {
            var lines = ser.Split(Environment.NewLine);

            // Add some comments to the config file to help explain some properties.
            void AddCommentToProperty(string propertyName, string comment) => AddCommentAfterFirst($"\"{propertyName}\":", comment);
            void AddCommentAfterFirst(string start, string comment)
            {
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i];

                    if (line.Trim().StartsWith(start))
                    {
                        lines[i] = $"{line} // {comment}";
                        return;
                    }
                }

                throw new KeyNotFoundException($"Could not find key {comment} in config lines.");
            }

            AddCommentToProperty(nameof(Config.DevOpsRepoOrganizationName), "The name of the organization as it appears in an Azure Dev Ops link. Ex: myorganization");
            AddCommentToProperty(nameof(Config.DevOpsRepoProjectName), "The name of the project as it appears in an Azure Dev Ops link. Ex: MyProject");
            AddCommentToProperty(nameof(Config.SlnDelayMs), "How long to wait between opening each next Visual Studio solution, in milliseconds. A value of at least ~5000 is recommended to allow VS enough time to load the solutions and place them in the Windows task bar in order.");
            AddCommentToProperty(nameof(Config.UrlDelayMs), "How long to wait between opening each next URL link, in milliseconds. Set to 0 for no delay.");
            AddCommentToProperty(nameof(ToolSuite.IsEnabled), "Disabled tool suites don't appear in search results.");
            AddCommentToProperty(nameof(ToolSuite.Links), "Starting set of common Azure links.");
            AddCommentToProperty("AppInsights", "Link name can be anything.");

            AddCommentToProperty("UT/Prod (Release)", "Also supports arrays.");
            AddCommentToProperty("UT/Prod", "Also supports arrays.");

            AddCommentAfterFirst("\"Prod\": [", "Also supports arrays.");

            ser = string.Join(Environment.NewLine, lines);
        }

        File.WriteAllText(path, ser);

        if (!madeNew)
            return config!;

        if (shouldWelcomeMessageRunSync)
            ShowWelcomeMessage(path);
        else
            _ = Task.Run(() => ShowWelcomeMessage(path));

        return config!;
    }

    private static void ShowWelcomeMessage(string configPath)
    {
        var openFile = MessageBox.Show("Thank you for installing PowerAzureRun!"
                + "\r\nYour configuration has been initialized."
                + "\r\n\r\nExample usage:"
                + "\r\n* `a dev qa mytool api keyvault repo` - Opens several links for MyTool."
                + "\r\n* `a plugin_config` - Opens your configuration's folder."
                + "\r\n* `a plugin_reload` - Reloads your configuration."
                + "\r\n\r\nOpen the configuration file?"
                + $"\r\n{configPath}",
                "[PowerAzureRun] Thank you :)",
                MessageBoxButton.YesNo, MessageBoxImage.Information);

        if (openFile == MessageBoxResult.Yes)
            AzureConfig.OpenInExplorer();
    }

    private static void AddDebug(Config config)
    {
        if (config.ToolSuites.Any())
            return;

        config.ToolSuites.Add(ToolSuite.CreateFake("MyTool"));
    }

    public static void OpenInExplorer()
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "explorer.exe",
                Arguments = $"/select,\"{AzureConfig.LoadedConfigPath}\""
            });
        }
        catch (Exception ex)
        {
            ex.Show();
        }
    }

    private static void InitForUnitTests() // Called via reflection because I'm devoid of morals.
    {
        if (_instance.IsValueCreated)
            throw new Exception();

        _bootstrap = new Config()
        {
            DevOpsRepoOrganizationName = "unittestsorg",
            DevOpsRepoProjectName = "UnitTestsOrg"
        };

        _bootstrap.ToolSuites.Add(ToolSuite.CreateFake("Back Scratcher", randomizeNumbers: true));
        _bootstrap.ToolSuites.Add(ToolSuite.CreateFake("Hacker Hacker", randomizeNumbers: true));
        _bootstrap.ToolSuites.Add(ToolSuite.CreateFake("Cat Remover", randomizeNumbers: true));
        _bootstrap.ToolSuites.Add(ToolSuite.CreateFake("Shake Zuler", randomizeNumbers: true));
        _bootstrap.ToolSuites.Add(ToolSuite.CreateFake("Mic Ruler", randomizeNumbers: true));
        _bootstrap.ToolSuites.Add(ToolSuite.CreateFake("Old Schooler", randomizeNumbers: true));
        _bootstrap.RegisterApps();

        var bootstrap = _bootstrap; // Preserve scope in case _bootstrap gets reassigned
        _instance = new Lazy<Config>(() => bootstrap);
    }
}
