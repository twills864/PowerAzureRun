using AzureConfigParser.Models;
using AzureConfigParser.Models.StringSuites;
using Newtonsoft.Json;
using PowerAzureRun.Shared.Extensions;
using PowerAzureRun.Shared.Util;
using System.Diagnostics;
using System.IO;
using System.Windows;

namespace AzureConfigParser;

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

    // TODO: Make configurable,add Firefox option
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

        // TODO: Make configurable, add Firefox option
        //[JsonProperty("ChromePath [TODO]")]
        //public string ChromePath { get; set; } = @"C:\Program Files\Google\Chrome\Application\chrome.exe";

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

        public List<ToolSuite> ToolSuites { get; private set; } = new List<ToolSuite>();

        public void RemoveDisabledToolSuites()
        {
            ToolSuites = ToolSuites.Where(x => x.IsEnabled).ToList();
        }
    }

    private static Config Instance
    {
        get
        {
            try {
                return _bootstrap ?? _instance.Value;
            }
            catch (Exception ex)
            {
                var temp = System.IO.Path.GetTempFileName();
                File.WriteAllText(temp, ex.Message);
                System.Diagnostics.Process.Start(@"C:\Program Files (x86)\Notepad++\notepad++.exe", temp);
                Thread.Sleep(5000);
                File.Delete(temp);
                throw;
            }
        }
    }

    private const string FileName = "!PowerAzureRunConfig.json";

    /// <summary>
    /// When debugging the lazy load, any time the debugger tries to access AzureConfig.Instance will cause the lazy load to throw an exception.
    /// This could be the user hovering over a generated property, reading a value from the watch window, etc.
    /// To patch it, give the debugger a dummy variable while the actual load is taking place.
    /// </summary>
    private static Config? _bootstrap = null;
    private static Lazy<Config> _instance = new Lazy<Config>(LoadConfig);
    private static Config LoadConfig()
    {
        _bootstrap = new Config()
        {
            DevOpsRepoOrganizationName = "myorganization",
            DevOpsRepoProjectName = "MyOrganization",
        };
        try
        {
            LoadedConfigPath = GetConfigPath();
            return Parse(LoadedConfigPath);
        }
        finally
        {
            _bootstrap = null;
        }
    }
    public static void ReloadConfig() => _instance = new Lazy<Config>(LoadConfig);

    public static string LoadedConfigPath { get; private set; } = null!;
    private static string GetConfigPath()
    {
        string currentDirPath = Directory.GetCurrentDirectory();
        string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        if (!currentDirPath.StartsWith(localAppData))
        {
            throw new Exception("PowerAzureRun is running from unexpected directory.\r\n\r\n" +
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

    private static Config Parse(string path)
    {
        string text = File.ReadAllText(path);
        Config? config = JsonConvert.DeserializeObject<Config>(text);

        bool madeNew = config is null;
        config ??= new();

        if (config.ToolSuites.Any())
        {
            config.RemoveDisabledToolSuites();
            return config!;
        }

        AddDebug(config); // Seed with MyTool for demonstration
        string ser = JsonConvert.SerializeObject(config, Formatting.Indented);

        if (madeNew)
        {
            var lines = ser.Split(Environment.NewLine);

            void AddComment(string propertyName, string comment)
            {
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i];

                    if (!line.Trim().StartsWith($"\"{propertyName}\":"))
                        continue;
                    lines[i] = $"{line} // {comment}";
                }
            }

            AddComment(nameof(Config.DevOpsRepoOrganizationName), "The name of the organization as it appears in an Azure Dev Ops link. Ex: myorganization");
            AddComment(nameof(Config.DevOpsRepoProjectName), "The name of the project as it appears in an Azure Dev Ops link. Ex: MyProject");
            AddComment(nameof(Config.SlnDelayMs), "How long to wait between opening each next Visual Studio solution, in milliseconds. A value of at least ~5000 is recommended to allow VS enough time to load the solutions and place them in the Windows task bar in order.");
            AddComment(nameof(Config.UrlDelayMs), "How long to wait between opening each next URL link, in milliseconds. Set to 0 for no delay.");

            ser = string.Join(Environment.NewLine, lines);
        }

        File.WriteAllText(path, ser);

        if (!madeNew)
            return config!;

        _ = Task.Run(() =>
        {
            var openFile = MessageBox.Show($"Thank you for installing PowerAzureRun! Your configuration has been initialized. Press OK to the open file.\r\n\r\n{path}", "[PowerAzureRun] Thank you :)", MessageBoxButton.OK, MessageBoxImage.Information);

            // I'm opening it even if you don't press OK >:)
            Process.Start(new ProcessStartInfo
            {
                FileName = path, // Use default program
                UseShellExecute = true
            });
        });

        return config!;
    }

    private static void AddDebug(Config config)
    {
        if (config.ToolSuites.Any())
            return;

        config.ToolSuites.Add(ToolSuite.CreateFake("MyTool"));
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

        var bootstrap = _bootstrap; // Preserve scope in case _bootstrap gets reassigned
        _instance = new Lazy<Config>(() => bootstrap);
    }
}
