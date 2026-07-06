using System;

namespace project_ia.utils.hotkeys;

[Flags]
public enum HotkeyModifiers : uint
{
    None = 0x0000,
    Alt = 0x0001,
    Control = 0x0002,
    Shift = 0x0004,
    Win = 0x0008
}

public enum HotkeyAction
{
    MinimizeWindow,
    ToggleMaximizeWindow,
    CloseWindow,
    ToggleAlwaysOnTop,
    ToggleClickThrough
}

public sealed class HotkeyChord
{
    public HotkeyModifiers Modifiers { get; set; }
    public string Key { get; set; } = "M";
}

public sealed class HotkeyBindings
{
    public HotkeyChord MinimizeWindow { get; set; } = new()
    {
        Modifiers = HotkeyModifiers.Control | HotkeyModifiers.Alt,
        Key = "M"
    };

    public HotkeyChord ToggleMaximizeWindow { get; set; } = new()
    {
        Modifiers = HotkeyModifiers.Control | HotkeyModifiers.Alt,
        Key = "X"
    };

    public HotkeyChord CloseWindow { get; set; } = new()
    {
        Modifiers = HotkeyModifiers.Control | HotkeyModifiers.Alt,
        Key = "Q"
    };

    public HotkeyChord ToggleAlwaysOnTop { get; set; } = new()
    {
        Modifiers = HotkeyModifiers.Control | HotkeyModifiers.Alt,
        Key = "T"
    };

    public HotkeyChord ToggleClickThrough { get; set; } = new()
    {
        Modifiers = HotkeyModifiers.Control | HotkeyModifiers.Alt,
        Key = "C"
    };
}
