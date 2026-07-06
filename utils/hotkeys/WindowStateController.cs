using Avalonia.Controls;
using System;

namespace project_ia.utils.hotkeys;

public interface IWindowStateController
{
    void ToggleMinimize();
    void ToggleMaximize();
    void ToggleAlwaysOnTop();
    void ToggleClickThrough();
    void Close();
}

public sealed class AvaloniaWindowStateController : IWindowStateController
{
    private readonly Window window;
    private WindowState lastNonMinimizedState = WindowState.Normal;
    private bool clickThroughEnabled;

    public AvaloniaWindowStateController(Window window)
    {
        this.window = window;
    }

    public void ToggleMinimize()
    {
        if (window.WindowState == WindowState.Minimized)
        {
            if (!window.IsVisible)
            {
                window.Show();
            }

            window.WindowState = lastNonMinimizedState;
            window.Activate();
            return;
        }

        lastNonMinimizedState = window.WindowState == WindowState.Minimized
            ? WindowState.Normal
            : window.WindowState;

        window.WindowState = WindowState.Minimized;
    }

    public void ToggleMaximize()
    {
        if (!window.IsVisible)
        {
            window.Show();
        }

        if (window.WindowState == WindowState.Minimized)
        {
            window.WindowState = WindowState.Maximized;
        }
        else
        {
            window.WindowState = window.WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;
        }

        if (window.WindowState != WindowState.Minimized)
        {
            lastNonMinimizedState = window.WindowState;
        }

        window.Activate();
    }

    public void Close()
    {
        Environment.Exit(0);
    }

    public void ToggleAlwaysOnTop()
    {
        window.Topmost = !window.Topmost;
    }

    public void ToggleClickThrough()
    {
        clickThroughEnabled = !clickThroughEnabled;
        project_ia.utils.ClickThrough.SetEnabled(window, clickThroughEnabled);
    }
}
