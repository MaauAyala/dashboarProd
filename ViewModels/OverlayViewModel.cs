using CommunityToolkit.Mvvm.ComponentModel;
using ProductivityOverlay.Services;
using System.Windows.Threading;

namespace ProductivityOverlay.ViewModels;

public partial class OverlayViewModel : ObservableObject
{
    private readonly ScreenTimeService _screenTime;
    private readonly ActivityMonitorService _activity;
    private readonly DispatcherTimer _timer;

    private long _totalTicks;
    private long _activeTicks;

    [ObservableProperty] private string _elapsedTime = "00:00:00";
    [ObservableProperty] private int _usagePercent;
    [ObservableProperty] private string _statusText = "Activo";
    [ObservableProperty] private bool _isActive = true;

    public OverlayViewModel()
    {
        _screenTime = new ScreenTimeService();
        _activity = new ActivityMonitorService();
        _screenTime.Start();

        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += OnTick;
        _timer.Start();
    }

    private void OnTick(object? sender, EventArgs e)
    {
        _totalTicks++;
        if (_activity.IsActive) _activeTicks++;

        ElapsedTime = _screenTime.Elapsed.ToString(@"hh\:mm\:ss");
        IsActive = _activity.IsActive;
        StatusText = IsActive ? "Laburando" : "Inactivo";
        UsagePercent = _totalTicks == 0 ? 0 : (int)(_activeTicks * 100.0 / _totalTicks);
    }

    public void Dispose()
    {
        _timer.Stop();
        _activity.Dispose();
    }
}
