using System.Globalization;

namespace PowerAzureRun.Shared.Util;

public static class AsyncUtil
{
    private static readonly TaskFactory _TaskFactory = new(CancellationToken.None, TaskCreationOptions.None, TaskContinuationOptions.None, TaskScheduler.Default);

    public static TResult RunSynchronously<TResult>(Func<Task<TResult>> func)
    {
        var principal = Thread.CurrentPrincipal;
        var cultureUi = CultureInfo.CurrentUICulture;
        var culture = CultureInfo.CurrentCulture;

        return _TaskFactory.StartNew(() =>
        {
            Thread.CurrentPrincipal = principal;
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = cultureUi;
            return func();
        }).Unwrap()
          .ConfigureAwait(false)
          .GetAwaiter()
          .GetResult();
    }

    public static void RunSynchronously(Func<Task> func)
    {
        var principal = Thread.CurrentPrincipal;
        var cultureUi = CultureInfo.CurrentUICulture;
        var culture = CultureInfo.CurrentCulture;

        _TaskFactory.StartNew(() =>
        {
            Thread.CurrentPrincipal = principal;
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = cultureUi;
            return func();
        }).Unwrap()
          .ConfigureAwait(false)
          .GetAwaiter()
          .GetResult();
    }
}
