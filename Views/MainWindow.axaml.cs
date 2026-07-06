using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using project_ia.utils;
using project_ia.utils.hotkeys;

namespace project_ia.Views;

public partial class MainWindow : Window
{
    private readonly WindowHotkeyModule hotkeyModule;

    public MainWindow()
    {
        InitializeComponent();
        hotkeyModule = new WindowHotkeyModule(this);

        Opened += OnOpened;
        Closed += OnClosed;
    }

    private void OnOpened(object? sender, System.EventArgs e)
    {
        CaptureProtection.Enable(this, true);
        hotkeyModule.Start();
    }

    private void OnClosed(object? sender, System.EventArgs e)
    {
        hotkeyModule.Dispose();
    }

    private void OpacitySlider_ValueChanged(object? sender, RangeBaseValueChangedEventArgs e)
    {
        this.Opacity = e.NewValue;
        if (OpacityLabel != null)
            OpacityLabel.Text = $"{(int)(e.NewValue * 100)}%";
    }

    public bool TryRemapHotkey(HotkeyAction action, HotkeyChord chord, out string? error)
    {
        return hotkeyModule.TryRemap(action, chord, out error);
    }
}