using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace ProductivityOverlay.Services;

public class AppBarService
{
    [StructLayout(LayoutKind.Sequential)]
    private struct APPBARDATA
    {
        public uint cbSize;
        public IntPtr hWnd;
        public uint uCallbackMessage;
        public uint uEdge;
        public RECT rc;
        public int lParam;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT { public int left, top, right, bottom; }

    [DllImport("shell32.dll")] private static extern uint SHAppBarMessage(uint dwMessage, ref APPBARDATA pData);
    [DllImport("user32.dll")] private static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);
    [DllImport("user32.dll")] private static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint dwFlags);

    [StructLayout(LayoutKind.Sequential)]
    private struct MONITORINFO
    {
        public uint cbSize;
        public RECT rcMonitor;
        public RECT rcWork;
        public uint dwFlags;
    }

    private const uint ABM_NEW = 0, ABM_REMOVE = 1, ABM_QUERYPOS = 2, ABM_SETPOS = 3;
    private const uint ABE_TOP = 1;
    private const uint MONITOR_DEFAULTTONEAREST = 2;

    private readonly Window _window;
    private IntPtr _hwnd;
    private bool _registered;
    private readonly uint _callbackMsg;
    private double _barHeight;

    public AppBarService(Window window, double barHeight = 32)
    {
        _window = window;
        _barHeight = barHeight;
        _callbackMsg = RegisterWindowMessage("AppBarCallback_ProductivityOverlay");
    }

    [DllImport("user32.dll")] private static extern uint RegisterWindowMessage(string lpString);

    public void Register()
    {
        _hwnd = new WindowInteropHelper(_window).Handle;

        var data = new APPBARDATA
        {
            cbSize = (uint)Marshal.SizeOf<APPBARDATA>(),
            hWnd = _hwnd,
            uCallbackMessage = _callbackMsg
        };

        SHAppBarMessage(ABM_NEW, ref data);
        _registered = true;
        SetPosition();

        HwndSource.FromHwnd(_hwnd)?.AddHook(WndProc);
    }

    public void Unregister()
    {
        if (!_registered) return;
        var data = new APPBARDATA
        {
            cbSize = (uint)Marshal.SizeOf<APPBARDATA>(),
            hWnd = _hwnd
        };
        SHAppBarMessage(ABM_REMOVE, ref data);
        _registered = false;
    }

    private void SetPosition()
    {
        var mi = new MONITORINFO { cbSize = (uint)Marshal.SizeOf<MONITORINFO>() };
        GetMonitorInfo(MonitorFromWindow(_hwnd, MONITOR_DEFAULTTONEAREST), ref mi);

        int screenW = mi.rcMonitor.right - mi.rcMonitor.left;
        int dpi = GetDpi();
        int barH = (int)(_barHeight * dpi / 96.0);

        var data = new APPBARDATA
        {
            cbSize = (uint)Marshal.SizeOf<APPBARDATA>(),
            hWnd = _hwnd,
            uEdge = ABE_TOP,
            rc = new RECT
            {
                left = mi.rcMonitor.left,
                top = mi.rcMonitor.top,
                right = mi.rcMonitor.right,
                bottom = mi.rcMonitor.top + barH
            }
        };

        SHAppBarMessage(ABM_QUERYPOS, ref data);
        SHAppBarMessage(ABM_SETPOS, ref data);

        double scale = dpi / 96.0;
        _window.Dispatcher.Invoke(() =>
        {
            _window.Left = data.rc.left / scale;
            _window.Top = data.rc.top / scale;
            _window.Width = (data.rc.right - data.rc.left) / scale;
            _window.Height = (data.rc.bottom - data.rc.top) / scale;
        });
    }

    [DllImport("user32.dll")] private static extern IntPtr GetDC(IntPtr hWnd);
    [DllImport("user32.dll")] private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);
    [DllImport("gdi32.dll")] private static extern int GetDeviceCaps(IntPtr hdc, int nIndex);

    private int GetDpi()
    {
        IntPtr hdc = GetDC(_hwnd);
        int dpi = GetDeviceCaps(hdc, 88); // LOGPIXELSX
        ReleaseDC(_hwnd, hdc);
        return dpi == 0 ? 96 : dpi;
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == (int)_callbackMsg && (wParam.ToInt32() == 3 || wParam.ToInt32() == 4))
            SetPosition();
        return IntPtr.Zero;
    }
}
