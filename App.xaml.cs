using Hardcodet.Wpf.TaskbarNotification;
using System.Windows;

namespace ProductivityOverlay;

public partial class App : Application
{
    private MainWindow? _overlay;
    private TaskbarIcon? _tray;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        _tray = (TaskbarIcon)FindResource("TrayIcon");
        _overlay = new MainWindow();
        _overlay.Show();
    }

    private void OnConfig(object sender, RoutedEventArgs e)
    {
        _overlay?.OpenConfig();
    }

    private void OnExit(object sender, RoutedEventArgs e)
    {
        _tray?.Dispose();
        Shutdown();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _tray?.Dispose();
        base.OnExit(e);
    }
}
