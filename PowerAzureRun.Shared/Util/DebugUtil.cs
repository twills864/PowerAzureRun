using System.Diagnostics;
using System.Windows;

namespace PowerAzureRun.Shared.Util;

public static class DebugUtil
{
    public const bool IsDebug =
#if DEBUG
        true;
#else
        false;
#endif
    private const int SleepTimeMs = 100;
    [StackTraceHidden]
    [DebuggerStepThrough]
    public static void WaitForDebugger()
    {
        if (DidComputerJustTurnOn())
            return;

        if (Debugger.IsAttached)
        {
            System.Diagnostics.Debugger.Break();
            return;
        }

        MessageBoxResult answer = MessageBox.Show(GetAwaitDebuggerMessage(), "[PowerAzureRun]", MessageBoxButton.YesNo);

        if (answer != MessageBoxResult.Yes)
            return;

        while (!Debugger.IsAttached)
            Thread.Sleep(SleepTimeMs);

        System.Diagnostics.Debugger.Break();
    }

    [StackTraceHidden]
    [DebuggerStepThrough]
    public static async Task WaitForDebuggerAsync(bool showMessage = true)
    {
        if (DidComputerJustTurnOn())
            return;

        if (Debugger.IsAttached)
        {
            System.Diagnostics.Debugger.Break();
            return;
        }

        MessageBoxResult answer = default;
        await Task.Run(() => answer = MessageBox.Show(GetAwaitDebuggerMessage(), "[PowerAzureRun]", MessageBoxButton.YesNo));

        if (answer != MessageBoxResult.Yes)
            return;

        while (!Debugger.IsAttached)
            await Task.Delay(SleepTimeMs);

        System.Diagnostics.Debugger.Break();
    }
    private static string GetAwaitDebuggerMessage()
    {
        string stack = PrettyPrintStackTrace(1);
        string ret = $"Await debugger?\r\n\r\n{stack}";
        return ret;
    }


    public static string PrettyPrintStackTrace(int extraFramesToSkip = 0)
    {
        var trace = new StackTrace(
            skipFrames: extraFramesToSkip + 1, // + 1 is this frame
            fNeedFileInfo: true
        );

        string[] filters = [
            "at System.",
            "at Wox.",
            "at PowerLauncher.",
            "at MS."
        ];

        string formatted = string.Join(Environment.NewLine, trace.ToString()
            .Split(Environment.NewLine)
            .Select(line => line.Trim())
            .Where(line => !filters.Any(filter => line.StartsWith(filter)))
        );
        return formatted;
    }

    private static bool DidComputerJustTurnOn()
    {
        const int FiveMinutesMs = 5 * 60 * 1000;
        var msSinceTurnOn = Environment.TickCount64;
        return msSinceTurnOn < FiveMinutesMs;
    }
}
