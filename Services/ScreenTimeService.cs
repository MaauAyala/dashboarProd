using System.Diagnostics;

namespace ProductivityOverlay.Services;

public class ScreenTimeService
{
    private readonly Stopwatch _stopwatch = new();

    public void Start() => _stopwatch.Start();
    public TimeSpan Elapsed => _stopwatch.Elapsed;
}
