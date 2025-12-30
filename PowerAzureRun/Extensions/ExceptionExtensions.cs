using System.Windows;

namespace Community.PowerToys.Run.Plugin.PowerAzureRun.Extensions;

public static class ExceptionExtensions
{
    public static MessageBoxResult ShowMessageBox(this Exception ex)
    {
        return MessageBox.Show(ex.Message, ex.GetType().Name, MessageBoxButton.OK, MessageBoxImage.Error);
    }
}
