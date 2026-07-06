using Avalonia.Controls;

namespace project_ia.utils.hotkeys;

public sealed class WindowHotkeyModule : System.IDisposable
{
    private readonly HotkeyConfigurationManager configurationManager;
    private readonly IGlobalHotkeyService hotkeyService;

    public WindowHotkeyModule(Window window)
    {
        configurationManager = new HotkeyConfigurationManager(new JsonHotkeyBindingsStore());
        hotkeyService = new WindowsGlobalHotkeyService(
            window,
            new AvaloniaWindowStateController(window),
            configurationManager);
    }

    public bool Start()
    {
        return hotkeyService.TryStart();
    }

    public bool TryRemap(HotkeyAction action, HotkeyChord chord, out string? error)
    {
        if (!configurationManager.TryRemap(action, chord, out error))
        {
            return false;
        }

        return hotkeyService.TryReload();
    }

    public void Dispose()
    {
        hotkeyService.Dispose();
    }
}
