using System.Windows;

namespace PowerAzureRun.Shared.Extensions;

public static class ExceptionExtensions
{
    extension(Exception exception)
    {
        public MessageBoxResult Prompt(MessageBoxButton messageBoxButton = MessageBoxButton.OK, MessageBoxImage image = MessageBoxImage.Error)
        {
            return MessageBox.Show($"{exception.Message}\r\n\r\n{exception.StackTrace}", $"[PowerAzureRun] {exception.GetType().Name}", messageBoxButton, image);
        }

        public Exception Show()
        {
            Prompt(exception);
            return exception;
        }
    }
}
