using System.Runtime.InteropServices;

namespace ProductivityOverlay.Services;

public static class TaskbarHelper
{
    [DllImport("user32.dll")] private static extern IntPtr FindWindow(string lpClassName, string? lpWindowName);
    [DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

    [StructLayout(LayoutKind.Sequential)]
    public struct RECT { public int Left, Top, Right, Bottom; }

    public static RECT GetTaskbarRect()
    {
        var hwnd = FindWindow("Shell_TrayWnd", null);
        GetWindowRect(hwnd, out var rect);
        return rect;
    }

    public static double GetTaskbarHeight()
    {
        var r = GetTaskbarRect();
        return r.Bottom - r.Top;
    }
}
