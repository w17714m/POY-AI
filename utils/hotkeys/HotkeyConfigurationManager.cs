using System;
using System.Diagnostics;

namespace project_ia.utils.hotkeys;

public interface IHotkeyBindingsStore
{
    HotkeyBindings Load();
    void Save(HotkeyBindings bindings);
}

public sealed class HotkeyConfigurationManager
{
    private readonly IHotkeyBindingsStore store;

    public HotkeyConfigurationManager(IHotkeyBindingsStore store)
    {
        this.store = store;
        Bindings = store.Load();
        Normalize();
    }

    public HotkeyBindings Bindings { get; private set; }

    public HotkeyChord GetChord(HotkeyAction action)
    {
        return action switch
        {
            HotkeyAction.MinimizeWindow => Bindings.MinimizeWindow,
            HotkeyAction.ToggleMaximizeWindow => Bindings.ToggleMaximizeWindow,
            HotkeyAction.CloseWindow => Bindings.CloseWindow,
            HotkeyAction.ToggleAlwaysOnTop => Bindings.ToggleAlwaysOnTop,
            HotkeyAction.ToggleClickThrough => Bindings.ToggleClickThrough,
            _ => throw new ArgumentOutOfRangeException(nameof(action), action, "Acción de hotkey no soportada.")
        };
    }

    public bool TryRemap(HotkeyAction action, HotkeyChord chord, out string? error)
    {
        if (!VirtualKeyParser.TryParse(chord.Key, out _))
        {
            error = $"La tecla '{chord.Key}' no es válida para hotkeys globales.";
            return false;
        }

        var updated = Clone(Bindings);
        switch (action)
        {
            case HotkeyAction.MinimizeWindow:
                updated.MinimizeWindow = chord;
                break;
            case HotkeyAction.ToggleMaximizeWindow:
                updated.ToggleMaximizeWindow = chord;
                break;
            case HotkeyAction.CloseWindow:
                updated.CloseWindow = chord;
                break;
            case HotkeyAction.ToggleAlwaysOnTop:
                updated.ToggleAlwaysOnTop = chord;
                break;
            case HotkeyAction.ToggleClickThrough:
                updated.ToggleClickThrough = chord;
                break;
            default:
                error = "Acción de hotkey no soportada.";
                return false;
        }

        if (HasDuplicates(updated))
        {
            error = "No puedes asignar la misma combinación a múltiples acciones.";
            return false;
        }

        try
        {
            store.Save(updated);
            Bindings = updated;
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            Trace.TraceError($"No se pudo guardar la configuración de hotkeys: {ex}");
            error = "No se pudo guardar la configuración de hotkeys.";
            return false;
        }
    }

    private void Normalize()
    {
        Bindings.MinimizeWindow ??= new HotkeyChord();
        Bindings.ToggleMaximizeWindow ??= new HotkeyChord { Key = "X" };
        Bindings.CloseWindow ??= new HotkeyChord { Key = "Q" };
        Bindings.ToggleAlwaysOnTop ??= new HotkeyChord { Key = "T" };
        Bindings.ToggleClickThrough ??= new HotkeyChord { Key = "C" };

        if (!VirtualKeyParser.TryParse(Bindings.MinimizeWindow.Key, out _))
        {
            Bindings.MinimizeWindow.Key = "M";
        }

        if (!VirtualKeyParser.TryParse(Bindings.ToggleMaximizeWindow.Key, out _))
        {
            Bindings.ToggleMaximizeWindow.Key = "X";
        }

        if (!VirtualKeyParser.TryParse(Bindings.CloseWindow.Key, out _))
        {
            Bindings.CloseWindow.Key = "Q";
        }

        if (!VirtualKeyParser.TryParse(Bindings.ToggleAlwaysOnTop.Key, out _))
        {
            Bindings.ToggleAlwaysOnTop.Key = "T";
        }

        if (!VirtualKeyParser.TryParse(Bindings.ToggleClickThrough.Key, out _))
        {
            Bindings.ToggleClickThrough.Key = "C";
        }

        if (Bindings.MinimizeWindow.Modifiers == HotkeyModifiers.None)
        {
            Bindings.MinimizeWindow.Modifiers = HotkeyModifiers.Control | HotkeyModifiers.Alt;
        }

        if (Bindings.ToggleMaximizeWindow.Modifiers == HotkeyModifiers.None)
        {
            Bindings.ToggleMaximizeWindow.Modifiers = HotkeyModifiers.Control | HotkeyModifiers.Alt;
        }

        if (Bindings.CloseWindow.Modifiers == HotkeyModifiers.None)
        {
            Bindings.CloseWindow.Modifiers = HotkeyModifiers.Control | HotkeyModifiers.Alt;
        }

        if (Bindings.ToggleAlwaysOnTop.Modifiers == HotkeyModifiers.None)
        {
            Bindings.ToggleAlwaysOnTop.Modifiers = HotkeyModifiers.Control | HotkeyModifiers.Alt;
        }

        if (Bindings.ToggleClickThrough.Modifiers == HotkeyModifiers.None)
        {
            Bindings.ToggleClickThrough.Modifiers = HotkeyModifiers.Control | HotkeyModifiers.Alt;
        }

        if (HasDuplicates(Bindings))
        {
            Bindings.ToggleMaximizeWindow = new HotkeyChord
            {
                Modifiers = HotkeyModifiers.Control | HotkeyModifiers.Alt,
                Key = "X"
            };
            Bindings.CloseWindow = new HotkeyChord
            {
                Modifiers = HotkeyModifiers.Control | HotkeyModifiers.Alt,
                Key = "Q"
            };
            Bindings.ToggleAlwaysOnTop = new HotkeyChord
            {
                Modifiers = HotkeyModifiers.Control | HotkeyModifiers.Alt,
                Key = "T"
            };
            Bindings.ToggleClickThrough = new HotkeyChord
            {
                Modifiers = HotkeyModifiers.Control | HotkeyModifiers.Alt,
                Key = "C"
            };
        }
    }

    private static bool SameShortcut(HotkeyChord left, HotkeyChord right)
    {
        return left.Modifiers == right.Modifiers &&
               string.Equals(left.Key, right.Key, StringComparison.OrdinalIgnoreCase);
    }

    private static HotkeyBindings Clone(HotkeyBindings source)
    {
        return new HotkeyBindings
        {
            MinimizeWindow = new HotkeyChord
            {
                Modifiers = source.MinimizeWindow.Modifiers,
                Key = source.MinimizeWindow.Key
            },
            ToggleMaximizeWindow = new HotkeyChord
            {
                Modifiers = source.ToggleMaximizeWindow.Modifiers,
                Key = source.ToggleMaximizeWindow.Key
            },
            CloseWindow = new HotkeyChord
            {
                Modifiers = source.CloseWindow.Modifiers,
                Key = source.CloseWindow.Key
            },
            ToggleAlwaysOnTop = new HotkeyChord
            {
                Modifiers = source.ToggleAlwaysOnTop.Modifiers,
                Key = source.ToggleAlwaysOnTop.Key
            },
            ToggleClickThrough = new HotkeyChord
            {
                Modifiers = source.ToggleClickThrough.Modifiers,
                Key = source.ToggleClickThrough.Key
            }
        };
    }

    private static bool HasDuplicates(HotkeyBindings bindings)
    {
        return SameShortcut(bindings.MinimizeWindow, bindings.ToggleMaximizeWindow) ||
               SameShortcut(bindings.MinimizeWindow, bindings.CloseWindow) ||
               SameShortcut(bindings.MinimizeWindow, bindings.ToggleAlwaysOnTop) ||
               SameShortcut(bindings.MinimizeWindow, bindings.ToggleClickThrough) ||
               SameShortcut(bindings.ToggleMaximizeWindow, bindings.CloseWindow) ||
               SameShortcut(bindings.ToggleMaximizeWindow, bindings.ToggleAlwaysOnTop) ||
               SameShortcut(bindings.ToggleMaximizeWindow, bindings.ToggleClickThrough) ||
               SameShortcut(bindings.CloseWindow, bindings.ToggleAlwaysOnTop) ||
               SameShortcut(bindings.CloseWindow, bindings.ToggleClickThrough) ||
               SameShortcut(bindings.ToggleAlwaysOnTop, bindings.ToggleClickThrough);
    }
}
