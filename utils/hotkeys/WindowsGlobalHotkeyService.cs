using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Avalonia.Controls;
using Avalonia.Threading;

namespace project_ia.utils.hotkeys;

public interface IGlobalHotkeyService : IDisposable
{
    bool TryStart();
    bool TryReload();
}

public sealed class WindowsGlobalHotkeyService : IGlobalHotkeyService
{
    // Low-level keyboard hook constantes
    private const int WH_KEYBOARD_LL = 13;
    private const int WM_KEYDOWN = 0x0100;
    private const int WM_KEYUP = 0x0101;
    private const int WM_SYSKEYDOWN = 0x0104;
    private const int WM_SYSKEYUP = 0x0105;

    // Virtual keys para modificadores
    private const int VK_CONTROL = 0x11;
    private const int VK_MENU = 0x12;   // Alt genérico
    private const int VK_SHIFT = 0x10;
    private const int VK_LCONTROL = 0xA2;
    private const int VK_RCONTROL = 0xA3;
    private const int VK_LMENU = 0xA4;   // Alt izquierdo
    private const int VK_RMENU = 0xA5;   // Alt derecho
    private const int VK_LSHIFT = 0xA0;
    private const int VK_RSHIFT = 0xA1;
    private const int VK_LWIN = 0x5B;
    private const int VK_RWIN = 0x5C;

    private readonly IWindowStateController stateController;
    private readonly HotkeyConfigurationManager configuration;

    private IntPtr hookHandle = IntPtr.Zero;
    private LowLevelKeyboardProc? hookDelegate;
    private bool started;

    // Tabla chord → acción (reconstruida en cada TryReload)
    private readonly List<(HotkeyChord chord, uint vk, HotkeyAction action)> bindings = new();
    private readonly HashSet<uint> swallowedKeys = new();

    public WindowsGlobalHotkeyService(
        Window window,
        IWindowStateController stateController,
        HotkeyConfigurationManager configuration)
    {
        this.stateController = stateController;
        this.configuration = configuration;
    }

    public bool TryStart()
    {
        if (started) return true;
        if (!OperatingSystem.IsWindows()) return false;

        RebuildBindings();
        return InstallHook();
    }

    public bool TryReload()
    {
        RebuildBindings();
        if (!started) return InstallHook();
        return true;
    }

    public void Dispose() => RemoveHook();

    // ── Bindings ─────────────────────────────────────────────────────────────

    private void RebuildBindings()
    {
        bindings.Clear();

        AddBinding(HotkeyAction.MinimizeWindow,       configuration.GetChord(HotkeyAction.MinimizeWindow));
        AddBinding(HotkeyAction.ToggleMaximizeWindow, configuration.GetChord(HotkeyAction.ToggleMaximizeWindow));
        AddBinding(HotkeyAction.CloseWindow,          configuration.GetChord(HotkeyAction.CloseWindow));
        AddBinding(HotkeyAction.ToggleAlwaysOnTop,    configuration.GetChord(HotkeyAction.ToggleAlwaysOnTop));
        AddBinding(HotkeyAction.ToggleClickThrough,   configuration.GetChord(HotkeyAction.ToggleClickThrough));
    }

    private void AddBinding(HotkeyAction action, HotkeyChord chord)
    {
        if (VirtualKeyParser.TryParse(chord.Key, out var vk))
            bindings.Add((chord, vk, action));
        else
            Trace.TraceError($"Tecla inválida para hotkey: '{chord.Key}'.");
    }

    // ── Hook ─────────────────────────────────────────────────────────────────

    private bool InstallHook()
    {
        hookDelegate = HookCallback;

        // Instalar con el módulo del proceso actual — hModule=null equivale a la aplicación
        using var mod = Process.GetCurrentProcess().MainModule!;
        hookHandle = SetWindowsHookEx(WH_KEYBOARD_LL, hookDelegate,
                                      GetModuleHandle(mod.ModuleName!), 0);

        if (hookHandle == IntPtr.Zero)
        {
            Trace.TraceError($"SetWindowsHookEx falló. Error={Marshal.GetLastWin32Error()}");
            hookDelegate = null;
            return false;
        }

        started = true;
        return true;
    }

    private void RemoveHook()
    {
        if (hookHandle != IntPtr.Zero)
        {
            UnhookWindowsHookEx(hookHandle);
            hookHandle = IntPtr.Zero;
        }
        hookDelegate = null;
        started = false;
    }

    // ── Callback ─────────────────────────────────────────────────────────────

    private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (nCode < 0)
            return CallNextHookEx(hookHandle, nCode, wParam, lParam);

        var info = Marshal.PtrToStructure<KBDLLHOOKSTRUCT>(lParam);
        var vk   = info.vkCode;
        var msg  = (int)wParam;
        bool isDown = msg == WM_KEYDOWN || msg == WM_SYSKEYDOWN;
        bool isUp = msg == WM_KEYUP || msg == WM_SYSKEYUP;

        if (!isDown && !isUp)
            return CallNextHookEx(hookHandle, nCode, wParam, lParam);

        // Si consumimos el key-down de una hotkey configurada, también consumimos su key-up.
        if (isUp && swallowedKeys.Remove(vk))
            return (IntPtr)1;

        // Solo evaluar combinaciones en key-down de teclas no modificadoras.
        if (!isDown || IsModifierKey(vk))
            return CallNextHookEx(hookHandle, nCode, wParam, lParam);

        // Evitar auto-repeat: una ejecución por pulsación física.
        if (swallowedKeys.Contains(vk))
            return (IntPtr)1;

        var currentMods = CurrentModifiersFromKeyboardState();

        foreach (var (chord, bindVk, action) in bindings)
        {
            if (vk != bindVk) continue;
            if (currentMods != chord.Modifiers) continue;

            // La combinación coincide: ejecutar y consumir globalmente.
            swallowedKeys.Add(vk);
            Dispatcher.UIThread.Post(() => Execute(action));
            return (IntPtr)1;
        }

        return CallNextHookEx(hookHandle, nCode, wParam, lParam);
    }

    private void Execute(HotkeyAction action)
    {
        switch (action)
        {
            case HotkeyAction.MinimizeWindow:       stateController.ToggleMinimize();   break;
            case HotkeyAction.ToggleMaximizeWindow: stateController.ToggleMaximize();   break;
            case HotkeyAction.CloseWindow:          stateController.Close();            break;
            case HotkeyAction.ToggleAlwaysOnTop:    stateController.ToggleAlwaysOnTop();break;
            case HotkeyAction.ToggleClickThrough:   stateController.ToggleClickThrough(); break;
        }
    }

    // ── Modificadores ────────────────────────────────────────────────────────

    private static HotkeyModifiers CurrentModifiersFromKeyboardState()
    {
        var m = HotkeyModifiers.None;

        bool ctrl = IsKeyDown(VK_CONTROL) || IsKeyDown(VK_LCONTROL) || IsKeyDown(VK_RCONTROL);
        bool alt = IsKeyDown(VK_MENU) || IsKeyDown(VK_LMENU) || IsKeyDown(VK_RMENU);
        bool shift = IsKeyDown(VK_SHIFT) || IsKeyDown(VK_LSHIFT) || IsKeyDown(VK_RSHIFT);
        bool win = IsKeyDown(VK_LWIN) || IsKeyDown(VK_RWIN);

        if (ctrl) m |= HotkeyModifiers.Control;
        if (alt) m |= HotkeyModifiers.Alt;
        if (shift) m |= HotkeyModifiers.Shift;
        if (win) m |= HotkeyModifiers.Win;

        return m;
    }

    private static bool IsKeyDown(int virtualKey) => (GetAsyncKeyState(virtualKey) & 0x8000) != 0;

    private static bool IsModifierKey(uint vk) =>
        vk is VK_CONTROL or VK_LCONTROL or VK_RCONTROL
           or VK_MENU    or VK_LMENU    or VK_RMENU
           or VK_SHIFT   or VK_LSHIFT   or VK_RSHIFT
           or VK_LWIN     or VK_RWIN;

    // ── P/Invoke ─────────────────────────────────────────────────────────────

    [StructLayout(LayoutKind.Sequential)]
    private struct KBDLLHOOKSTRUCT
    {
        public uint   vkCode;
        public uint   scanCode;
        public uint   flags;
        public uint   time;
        public IntPtr dwExtraInfo;
    }

    private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn,
                                                  IntPtr hMod, uint dwThreadId);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnhookWindowsHookEx(IntPtr hhk);

    [DllImport("user32.dll")]
    private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode,
                                                IntPtr wParam, IntPtr lParam);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern IntPtr GetModuleHandle(string lpModuleName);

    [DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int vKey);
}
