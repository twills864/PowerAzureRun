using Autypo;
using Autypo.Configuration;

namespace PowerAzureRun.Shared.Util;

public static class AutypoUtil
{
    /// <summary>
    /// Synchronous implementation of <see cref="AutypoFactory.CreateCompleteAsync>"/>
    /// </summary>
    public static IAutypoComplete CreateCompleteSynchronously(Action<AutypoConfigurationBuilder<string>> configure, CancellationToken cancellationToken = default(CancellationToken))
    {
        return AsyncUtil.RunSynchronously(async () => await AutypoFactory.CreateCompleteAsync(configure, cancellationToken));
    }
}
