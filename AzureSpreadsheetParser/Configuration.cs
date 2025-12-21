using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace AzureSpreadsheetParser;

public static class Configuration
{
    private const string FileName = "Configuration.json";
    // TODO: Better config file
    private static readonly Lazy<JsonNode> _root = new(static () =>
    {
        string? path = null;

        DirectoryInfo dir = new(Directory.GetCurrentDirectory());

        do
        {
            path = Directory.EnumerateFiles(dir.FullName, FileName, SearchOption.TopDirectoryOnly).FirstOrDefault();
            dir = dir.Parent;
        }
        while (path == null && dir != null && dir.Exists);

        if (path == null)
            throw new FileNotFoundException($"Failed to load {FileName}");

        using var stream = File.OpenRead(path);
        return JsonNode.Parse(stream, new JsonNodeOptions
        {
            PropertyNameCaseInsensitive = true
        })!;
    });
    private static JsonNode Root => _root.Value;
    private static JsonObject JObject => (JsonObject) Root;


    /// <summary>
    /// <example><code>myorganization</code></example>
    /// </summary>
    public static string RepoOrganizationName => JObject["RepoOrganizationName"].GetValue<string>();

    /// <summary>
    /// <example><code>MyProject</code></example>
    /// </summary>
    public static string RepoProjectName => JObject["RepoProjectName"].GetValue<string>();
}
