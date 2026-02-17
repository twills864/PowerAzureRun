namespace PowerAzureRun.Shared.Util;

public static class PathUtil
{
    public static string NormalizePath(string path) => path.Replace('\\', '/');
}
