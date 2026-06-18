using ProductivityOverlay.Models;
using ProductivityOverlay.ViewModels;
using ProductivityOverlay.Views;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace ProductivityOverlay;

public partial class MainWindow : Window
{
    private readonly OverlayViewModel _vm;
    private readonly OverlaySettings _settings;
    private readonly DispatcherTimer _uiTimer;

    public MainWindow()
    {
        InitializeComponent();
        _settings = new OverlaySettings();
        _vm = new OverlayViewModel();

        Left = 20;
        Top = 20;

        _uiTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _uiTimer.Tick += UpdateUI;
        _uiTimer.Start();
    }

    private void UpdateUI(object? sender, EventArgs e)
    {
        TimeText.Text = _vm.ElapsedTime;
        StatusLabel.Text = _vm.StatusText;
        StatusDot.Fill = _vm.IsActive
            ? new SolidColorBrush(_settings.AccentColor)
            : new SolidColorBrush(Color.FromRgb(80, 80, 80));
        UsageBar.Value = _vm.UsagePercent;
        UsageBar.Foreground = new SolidColorBrush(_settings.AccentColor);
        PercentLabel.Text = $"{_vm.UsagePercent}%";
        TimeText.FontSize = _settings.FontSize;
        Opacity = _settings.Opacity;
    }

    private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        DragMove();
    }

    public void OpenConfig()
    {
        var configWin = new ConfigWindow(_settings);
        configWin.OnApplied += () => Opacity = _settings.Opacity;
        configWin.ShowDialog();
    }

    protected override void OnClosed(EventArgs e)
    {
        _uiTimer.Stop();
        _vm.Dispose();
        base.OnClosed(e);
    }
}
