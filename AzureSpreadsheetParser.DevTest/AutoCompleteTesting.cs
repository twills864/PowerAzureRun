using Autypo;
using Autypo.Configuration;
using AzureSpreadsheetParser.Models;
using PowerAzureRun.Shared.Extensions;
using PowerAzureRun.Shared.Util;

namespace AzureSpreadsheetParser.DevTest;

internal static class AutoCompleteTesting
{
    public static void TestAutoComplete(List<ToolSuite> tools)
    {
        var words = GetAutucompleteSource(tools);

        IAutypoComplete autypoComplete = AsyncUtil.RunSynchronously(async () => await AutypoFactory.CreateCompleteAsync(config => config
            .WithDataSource(words)
            .WithEagerLoading()
            .WithIndex(s => s, index => index.AddMinimumLengthQueryFilter(1))
        ));

        while (true)
        {
            Console.WriteLine("Enter search:");
            var line = Console.ReadLine();

            var list = autypoComplete.Complete(line!).ToDbList();
            foreach (var suggestion in list)
                Console.WriteLine($" - {suggestion}");

            Console.WriteLine();
        }
    }

    private static List<string> GetAutucompleteSource(List<ToolSuite> tools)
    {
        List<string> words =
        [
            "dev",
            "qa",
            "ut",
            "prod",

            "folder",
            "sln",

            "repo",
            "commits",
            "pushes",
            "branches",
            "tags",
            "pullrequests",

            "keyvault",
            "api",
            "web",
            "handlers",
            "fmp",
            "functions",

            "sqlServer",
            "sqlDatabase",

            "storage",

            .. tools.Select(x => x.ToolName.Replace(" ", "")),
        ];

        return words;
    }
}
