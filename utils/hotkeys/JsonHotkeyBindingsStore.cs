using System;
using System.Diagnostics;
using System.IO;
using System.Text.Json;

namespace project_ia.utils.hotkeys;

public sealed class JsonHotkeyBindingsStore : IHotkeyBindingsStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true
    };

    private readonly string filePath;

    public JsonHotkeyBindingsStore(string? filePath = null)
    {
        this.filePath = filePath ?? BuildDefaultPath();
    }

    public HotkeyBindings Load()
    {
        try
        {
            if (!File.Exists(filePath))
            {
                return new HotkeyBindings();
            }

            var json = File.ReadAllText(filePath);
            var loaded = JsonSerializer.Deserialize<HotkeyBindings>(json, SerializerOptions);
            return loaded ?? new HotkeyBindings();
        }
        catch (Exception ex)
        {
            Trace.TraceError($"No se pudo leer {filePath}: {ex}");
            return new HotkeyBindings();
        }
    }

    public void Save(HotkeyBindings bindings)
    {
        var directory = Path.GetDirectoryName(filePath);
        if (string.IsNullOrWhiteSpace(directory))
        {
            throw new InvalidOperationException("No se pudo resolver el directorio para guardar hotkeys.");
        }

        Directory.CreateDirectory(directory);
        var json = JsonSerializer.Serialize(bindings, SerializerOptions);
        File.WriteAllText(filePath, json);
    }

    private static string BuildDefaultPath()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        return Path.Combine(appData, "project_ia", "hotkeys.json");
    }
}
