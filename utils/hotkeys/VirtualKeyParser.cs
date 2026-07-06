using System;
using System.Collections.Generic;

namespace project_ia.utils.hotkeys;

public static class VirtualKeyParser
{
    private static readonly Dictionary<string, uint> SpecialKeys = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ESC"] = 0x1B,
        ["TAB"] = 0x09,
        ["ENTER"] = 0x0D,
        ["SPACE"] = 0x20,
        ["LEFT"] = 0x25,
        ["UP"] = 0x26,
        ["RIGHT"] = 0x27,
        ["DOWN"] = 0x28
    };

    public static bool TryParse(string key, out uint virtualKey)
    {
        virtualKey = 0;
        if (string.IsNullOrWhiteSpace(key))
        {
            return false;
        }

        var normalized = key.Trim().ToUpperInvariant();
        if (normalized.Length == 1)
        {
            var ch = normalized[0];
            if (ch is >= 'A' and <= 'Z')
            {
                virtualKey = ch;
                return true;
            }

            if (ch is >= '0' and <= '9')
            {
                virtualKey = ch;
                return true;
            }
        }

        if (normalized.StartsWith('F') &&
            int.TryParse(normalized[1..], out var fx) &&
            fx is >= 1 and <= 24)
        {
            virtualKey = (uint)(0x70 + fx - 1);
            return true;
        }

        return SpecialKeys.TryGetValue(normalized, out virtualKey);
    }
}
