using AzureSpreadsheetParser.Models;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Packaging;
using System.IO.Compression;
using System.Text;
using System.Xml.Linq;

namespace AzureSpreadsheetParser.Spreadsheet;

public class AzureSpreadsheet
{
    public ConfigPage Config { get; set; }

    public EnvironmentPage Dev { get; set; }
    public EnvironmentPage QA { get; set; }
    public EnvironmentPage UT { get; set; }
    public EnvironmentPage Prod { get; set; }

    private AzureSpreadsheet()
    {
        _toolSuites = new Lazy<List<ToolSuite>>(ToToolSuites, true);
    }

    private const string FileName = "Config.xlsx";

    public static AzureSpreadsheet Instance
    {
        get
        {
            try { return _instance.Value; }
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
    private static Lazy<AzureSpreadsheet> _instance = new(Load);

    private static AzureSpreadsheet Load()
    {
        string? path = null;

        string currentDirPath = GetConfigDirPath();
        DirectoryInfo dir = new(currentDirPath);

        do
        {
            path = Directory.EnumerateFiles(dir.FullName, FileName, SearchOption.TopDirectoryOnly).FirstOrDefault();
            dir = dir.Parent!;
        }
        while (path == null && dir != null && dir.Exists);

        if (path == null)
            throw new FileNotFoundException($"Failed to load {FileName}.\r\n Current directory: {Directory.GetCurrentDirectory()}\r\nSearched directory: {currentDirPath}");

        return Parse(path);
    }

    private static string GetConfigDirPath()
    {
        string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string currentDirPath = Directory.GetCurrentDirectory();
        if (currentDirPath.StartsWith(localAppData))
            currentDirPath = $@"{localAppData}\Microsoft\PowerToys\PowerToys Run\Plugins\PowerAzureRun";
        return currentDirPath;
    }

    private static AzureSpreadsheet Parse(string path)
    {
        XLWorkbook? workbook = null;
        try
        {
            try
            {
                workbook = new XLWorkbook(path);
            }
            catch (OpenXmlPackageException)
            {
                // Saving .xlsx files with LibreOffice sometimes saves it in a format that ClosedXML doesn't like.
                string sanitized = OpenXmlPreflightSanitizer.Sanitize(path);
                workbook = new XLWorkbook(sanitized);
            }

            var ret = new AzureSpreadsheet
            {
                Config = new ConfigPage(workbook.Worksheet("Config")),

                Dev = new EnvironmentPage(workbook.Worksheet("Dev")),
                QA = new EnvironmentPage(workbook.Worksheet("QA")),
                UT = new EnvironmentPage(workbook.Worksheet("UT")),
                Prod = new EnvironmentPage(workbook.Worksheet("Prod")),
            };
            return ret;
        }
        finally
        {
            workbook?.Dispose();
        }
    }

    public List<ToolSuite> ToolSuites => _toolSuites?.Value!;
    private Lazy<List<ToolSuite>> _toolSuites;
    private List<ToolSuite> ToToolSuites()
    {
        var tools = new List<ToolSuite>();
        foreach (EnvironmentPage envPage in new[] { Dev, QA, UT, Prod }.Where(x => x is not null))
        {
            foreach (var row in envPage.Rows)
            {
                var tool = tools.FirstOrDefault(t => t.ToolName == row.Tool);
                if (tool == null)
                {
                    tool = new ToolSuite(row)
                    {
                        ToolName = row.Tool,

                        Folder = row.Folder,
                        Solution = row.Solution,

                        DevOps = new DevOpsSuite()
                        {
                            RepoName = row.DevOpsRepoName,

                            Pipeline = row.Pipeline,
                            Release = row.Release
                        },

                        Portal = new PortalSuite()
                        {
                            ToolName = row.Tool,
                        }
                    };
                    tool.FillRoot();
                    tools.Add(tool);
                }

                var portalEnv = envPage.Name switch
                {
                    "Dev" => tool.Portal.Dev ??= new PortalEnvironmentSuite() { EnvironmentName = "Dev" },
                    "QA" => tool.Portal.QA ??= new PortalEnvironmentSuite() { EnvironmentName = "QA" },
                    "UT" => tool.Portal.UT ??= new PortalEnvironmentSuite() { EnvironmentName = "UT" },
                    "Prod" => tool.Portal.Prod ??= new PortalEnvironmentSuite() { EnvironmentName = "Prod" },
                    _ => throw new FormatException($"Unknown environment page name {envPage.Name}")
                };

                portalEnv.KeyVault = row.KeyVault;
                portalEnv.AppInsights = row.AppInsights;

                portalEnv.Apps.Api = row.ApiAppService;
                portalEnv.Apps.Web = row.WebAppService;
                portalEnv.Apps.Handlers = row.HandlersAppService;
                portalEnv.Apps.FailedMessageHandlers = row.FailedMessageHandlersAppService;
                portalEnv.Apps.Functions = row.FunctionApp;

                portalEnv.SqlDatabase = row.SqlDatabase;
                portalEnv.SqlServer = row.SqlServer;
                portalEnv.Storage = row.Storage;

                portalEnv.FillRoot(tool, tool.Portal);
            }
        }
        return tools;
    }

    #region AI Slop
    private static byte[] ReadAllBytesEvenIfInUse(string path)
    {
        // Open with shared read/write access
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        var buffer = new byte[stream.Length];

        int offset = 0;
        while (offset < buffer.Length)
        {
            int read = stream.Read(buffer, offset, buffer.Length - offset);
            if (read == 0)
                break;

            offset += read;
        }

        return buffer;
    }


    private static class OpenXmlPreflightSanitizer
    {
        // The specific mismatch from your exception
        private const string LabelInfoPartName = "/docMetadata/LabelInfo.xml";
        private const string ExpectedLabelContentType = "application/vnd.ms-office.classificationlabels+xml";
        private const string GenericXmlContentType = "application/xml";

        /// <summary>
        /// Sanitizes an OpenXML package (.docx/.xlsx/.pptx) so the OpenXML SDK can open it.
        /// Creates a sanitized copy by default (recommended).
        /// </summary>
        /// <param name="inputPath">Path to .docx/.xlsx/.pptx</param>
        /// <param name="outputPath">
        /// Output path; if null, creates "<name>.sanitized<ext>" next to the input.
        /// </param>
        /// <param name="stripLabelInfo">
        /// If true, removes /docMetadata/LabelInfo.xml (and its content type override) instead of fixing the content type.
        /// Use this if you don't care about sensitivity labels.
        /// </param>
        /// <returns>The output path (sanitized file).</returns>
        public static string Sanitize(string inputPath, string? outputPath = null, bool stripLabelInfo = false)
        {
            if (string.IsNullOrWhiteSpace(inputPath))
                throw new ArgumentException("Input path is required.", nameof(inputPath));

            if (!File.Exists(inputPath))
                throw new FileNotFoundException("OpenXML file not found.", inputPath);

            string ext = Path.GetExtension(inputPath).ToLowerInvariant();
            if (ext is not (".docx" or ".xlsx" or ".pptx" or ".docm" or ".xlsm" or ".pptm"))
                throw new ArgumentException($"Unsupported extension '{ext}'. Expected an OpenXML file (.docx/.xlsx/.pptx/.docm/.xlsm/.pptm).", nameof(inputPath));

            outputPath ??= Path.Combine(
                Path.GetDirectoryName(inputPath)!,
                Path.GetFileNameWithoutExtension(inputPath) + ".sanitized" + Path.GetExtension(inputPath));

            // Copy first (safer than in-place surgery)
            File.Copy(inputPath, outputPath, overwrite: true);

            using var fs = new FileStream(outputPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
            using var zip = new ZipArchive(fs, ZipArchiveMode.Update, leaveOpen: false);

            bool changed = false;

            // 1) Fix [Content_Types].xml override for LabelInfo
            changed |= FixContentTypes(zip, stripLabelInfo);

            // 2) Optionally remove the part itself (common "just open it" workaround)
            if (stripLabelInfo)
            {
                changed |= DeleteEntryIfExists(zip, "docMetadata/LabelInfo.xml");
            }

            // If we made no changes, the copy is identical — still fine.
            // But you can optionally delete it if you want.
            return outputPath;
        }

        private static bool FixContentTypes(ZipArchive zip, bool stripLabelInfo)
        {
            var ctEntry = zip.GetEntry("[Content_Types].xml")
                ?? throw new InvalidDataException("Missing [Content_Types].xml. Not a valid OpenXML package.");

            XDocument doc;
            XNamespace ns;

            using (var s = ctEntry.Open())
            {
                doc = XDocument.Load(s, System.Xml.Linq.LoadOptions.PreserveWhitespace);
            }

            // Typically: <Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
            ns = doc.Root?.Name.Namespace ?? throw new InvalidDataException("[Content_Types].xml missing root element.");

            var root = doc.Root!;
            bool changed = false;

            // Find override for /docMetadata/LabelInfo.xml
            var overrides = root.Elements(ns + "Override").ToList();

            var labelOverride = overrides.FirstOrDefault(o =>
                string.Equals((string?)o.Attribute("PartName"), LabelInfoPartName, StringComparison.OrdinalIgnoreCase));

            if (stripLabelInfo)
            {
                if (labelOverride != null)
                {
                    labelOverride.Remove();
                    changed = true;
                }
            }
            else
            {
                if (labelOverride != null)
                {
                    var ctAttr = labelOverride.Attribute("ContentType");
                    var current = (string?)ctAttr;

                    // Only change if it's wrong or too-generic (your exact error case)
                    if (!string.Equals(current, ExpectedLabelContentType, StringComparison.OrdinalIgnoreCase))
                    {
                        labelOverride.SetAttributeValue("ContentType", ExpectedLabelContentType);
                        changed = true;
                    }
                }
                else
                {
                    // If the part exists but the override is missing, add it.
                    // Even if it doesn't exist, adding an override is harmless.
                    root.Add(new XElement(ns + "Override",
                        new XAttribute("PartName", LabelInfoPartName),
                        new XAttribute("ContentType", ExpectedLabelContentType)));

                    changed = true;
                }
            }

            // If something changed, rewrite entry
            if (changed)
            {
                // ZipArchive entry rewrite requires deleting + recreating or truncating carefully.
                // We'll delete and recreate to avoid leftover bytes.
                ctEntry.Delete();
                var newEntry = zip.CreateEntry("[Content_Types].xml", CompressionLevel.Optimal);

                using var outStream = newEntry.Open();
                using var writer = new StreamWriter(outStream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
                doc.Save(writer, System.Xml.Linq.SaveOptions.DisableFormatting);
            }

            return changed;
        }

        private static bool DeleteEntryIfExists(ZipArchive zip, string entryPath)
        {
            // Zip entries use forward slashes and no leading slash.
            var entry = zip.GetEntry(entryPath);
            if (entry == null) return false;

            entry.Delete();
            return true;
        }
    }
    #endregion
}