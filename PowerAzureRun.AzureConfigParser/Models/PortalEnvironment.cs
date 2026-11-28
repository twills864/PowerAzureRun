namespace PowerAzureRun.AzureConfigParser.Models;

public enum PortalEnvironment
{
    Dev = 1,
    QA = 2,
    UT = 3,
    Prod = 4,

    Unknown = 0,
}

public static class PortalEnvironmentUtil
{
    public static PortalEnvironment ToEnvironment(string environmentName)
    {
        if (string.IsNullOrWhiteSpace(environmentName))
            return PortalEnvironment.Unknown;

        string trimmed = environmentName.Trim();

        if (trimmed.Equals("dev", StringComparison.OrdinalIgnoreCase))
            return PortalEnvironment.Dev;
        else if (trimmed.Equals("qa", StringComparison.OrdinalIgnoreCase))
            return PortalEnvironment.QA;
        else if (trimmed.Equals("ut", StringComparison.OrdinalIgnoreCase) || (trimmed.Equals("uat", StringComparison.OrdinalIgnoreCase)))
            return PortalEnvironment.UT;
        else if (trimmed.Equals("prod", StringComparison.OrdinalIgnoreCase))
            return PortalEnvironment.Prod;

        return PortalEnvironment.Unknown;
    }
}