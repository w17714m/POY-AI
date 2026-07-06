namespace project_ia.utils;
using System;
using System.Runtime.InteropServices;
using Avalonia.Controls;

public static class CaptureProtection
{
    private const uint WDA_NONE = 0x00000000;
    private const uint WDA_EXCLUDEFROMCAPTURE = 0x00000011;

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetWindowDisplayAffinity(IntPtr hWnd, uint dwAffinity);

    public static bool Enable(Window window, bool exclude = true)
    {
        // Solo Windows: en Linux/Mac no existe esta API
        if (!OperatingSystem.IsWindows())
            return false;

        var handle = window.TryGetPlatformHandle();
        if (handle is null || handle.Handle == IntPtr.Zero)
            return false;

        // handle.Handle es el HWND en Windows
        return SetWindowDisplayAffinity(
            handle.Handle,
            exclude ? WDA_EXCLUDEFROMCAPTURE : WDA_NONE);
    }
}