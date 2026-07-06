namespace project_ia.utils;

using System;
using System.Runtime.InteropServices;
using Avalonia.Controls;

public static class ClickThrough
{
    private const int GWL_EXSTYLE = -20;
    private const int WS_EX_TRANSPARENT = 0x00000020;
    private const int WS_EX_LAYERED = 0x00080000;

    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW", SetLastError = true)]
    private static extern nint GetWindowLongPtr(nint hWnd, int nIndex);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW", SetLastError = true)]
    private static extern nint SetWindowLongPtr(nint hWnd, int nIndex, nint dwNewLong);

    public static void SetEnabled(Window window, bool enabled)
    {
        if (!OperatingSystem.IsWindows()) return;

        var handle = window.TryGetPlatformHandle();
        if (handle is null || handle.Handle == IntPtr.Zero) return;

        var hWnd = handle.Handle;
        var style = GetWindowLongPtr(hWnd, GWL_EXSTYLE);

        style = enabled
            ? style | WS_EX_TRANSPARENT | WS_EX_LAYERED
            : style & ~(nint)(WS_EX_TRANSPARENT);

        SetWindowLongPtr(hWnd, GWL_EXSTYLE, style);
    }
}
