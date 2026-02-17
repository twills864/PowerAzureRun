using System.Windows;

namespace PowerAzureRun.Shared.Extensions;

public static class ExceptionExtensions
{
    public static MessageBoxResult Prompt(this Exception exception, MessageBoxButton messageBoxButton = MessageBoxButton.OK, MessageBoxImage image = MessageBoxImage.Error)
    {
        return MessageBox.Show(exception.Message, $"[PowerAzureRun] {exception.GetType().Name}", messageBoxButton, image);
    }

    public static Exception Show(this Exception exception)
    {
        Prompt(exception);
        return exception;
    }
}
