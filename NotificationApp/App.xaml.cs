using System.Windows;
using System.Windows.Threading;

namespace NotificationApp;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        DispatcherUnhandledException += (_, args) =>
        {
            MessageBox.Show(
                args.Exception.Message,
                "Notification App Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            args.Handled = true;
            Shutdown(1);
        };

        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception ex)
            {
                MessageBox.Show(ex.Message, "Notification App Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        };

#if DEBUG
        Console.WriteLine("Notification app started. Look for the orange-ring bell on the RIGHT edge (middle height).");
        Console.WriteLine("Click the bell to expand. Press Escape or right-click -> Exit to quit.");
#endif

        var window = new MainWindow();
        MainWindow = window;
        window.Show();
    }
}
