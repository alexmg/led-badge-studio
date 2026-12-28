using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace LedBadgeStudio;

public static class BadgeStorage
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    public static string DefaultPresetsPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "LedBadgeStudio",
        "messages.json");

    public static List<BadgeMessage> CreateDefaults() =>
    [
        new(1, "IT WORKS!", 5, ScrollMode.Left, false),
        new(2, "Hello from AwAUI", 4, ScrollMode.Left, false),
        new(3, string.Empty, 3, ScrollMode.Left, false),
        new(4, string.Empty, 3, ScrollMode.Left, false),
        new(5, string.Empty, 3, ScrollMode.Left, false),
        new(6, string.Empty, 3, ScrollMode.Left, false),
        new(7, string.Empty, 3, ScrollMode.Left, false),
        new(8, string.Empty, 3, ScrollMode.Left, false),
    ];

    public static List<BadgeMessage> LoadJson(Stream stream)
    {
        var loaded = JsonSerializer.Deserialize<List<BadgeMessage>>(stream, JsonOptions);
        return loaded is null ? CreateDefaults() : BadgeProtocol.NormalizeSlots(loaded);
    }

    public static List<BadgeMessage> LoadJson(string path)
    {
        using var fs = File.OpenRead(path);
        return LoadJson(fs);
    }

    public static void SaveJson(Stream stream, IReadOnlyList<BadgeMessage> messages)
    {
        JsonSerializer.Serialize(stream, BadgeProtocol.NormalizeSlots(messages), JsonOptions);
    }

    public static void SaveJson(string path, IReadOnlyList<BadgeMessage> messages)
    {
        var dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);
        using var fs = File.Create(path);
        SaveJson(fs, messages);
    }

    /// <summary>
    /// Imports legacy SeBadge.exe MESSAGE.TXT format:
    ///   "MESSAGE1","3","left",0
    /// </summary>
    public static List<BadgeMessage> ImportLegacyMessageTxt(Stream stream) =>
        ImportLegacyMessageTxtWithWarnings(stream).Slots;

    public static (List<BadgeMessage> Slots, List<string> Warnings) ImportLegacyMessageTxtWithWarnings(Stream stream)
    {
        using var reader = new StreamReader(stream, Encoding.Latin1, leaveOpen: true);
        var lines = new List<string>();
        while (reader.ReadLine() is { } line)
            lines.Add(line);

        var warnings = new List<string>();
        int extraNonEmpty = 0;
        for (int i = BadgeProtocol.SlotCount; i < lines.Count; i++)
        {
            if (!string.IsNullOrWhiteSpace(lines[i]))
                extraNonEmpty++;
        }
        if (extraNonEmpty > 0)
            warnings.Add($"ignored {extraNonEmpty} extra line(s) after slot 8");

        var result = new List<BadgeMessage>(BadgeProtocol.SlotCount);
        for (int i = 0; i < BadgeProtocol.SlotCount; i++)
        {
            int slotNum = i + 1;
            if (i >= lines.Count || string.IsNullOrWhiteSpace(lines[i]))
            {
                result.Add(new BadgeMessage(slotNum, string.Empty, 3, ScrollMode.Left, false));
                continue;
            }

            var parts = ParseCsvLine(lines[i]);
            string rawText = parts.Count > 0 ? parts[0] : string.Empty;
            string text = BadgeProtocol.SanitizeMessageText(rawText, out bool hadCtrl, out bool truncated);
            if (truncated)
                warnings.Add($"slot {slotNum} text trimmed to {BadgeProtocol.MaxMessageLength} chars");
            else if (hadCtrl)
                warnings.Add($"slot {slotNum} control chars removed");

            int speed = 3;
            if (parts.Count > 1 && !string.IsNullOrWhiteSpace(parts[1]))
            {
                if (int.TryParse(parts[1], out int parsedSpeed))
                {
                    if (parsedSpeed < 1 || parsedSpeed > 8)
                        warnings.Add($"slot {slotNum} speed {parsedSpeed} clamped to {Math.Clamp(parsedSpeed, 1, 8)}");
                    speed = Math.Clamp(parsedSpeed, 1, 8);
                }
                else
                {
                    warnings.Add($"slot {slotNum} invalid speed '{parts[1]}' reset to 3");
                }
            }

            ScrollMode mode = ScrollMode.Left;
            if (parts.Count > 2 && !string.IsNullOrWhiteSpace(parts[2]))
            {
                string rawMode = parts[2].Trim().ToLowerInvariant();
                if (rawMode is not ("left" or "right" or "up" or "down" or "freeze"))
                    warnings.Add($"slot {slotNum} unknown mode '{parts[2]}' reset to Left");
                mode = ScrollModeExtensions.Parse(parts[2]);
            }

            bool flash = parts.Count > 3 && (parts[3].Trim() == "1" || string.Equals(parts[3].Trim(), "true", StringComparison.OrdinalIgnoreCase));
            result.Add(new BadgeMessage(slotNum, text, speed, mode, flash));
        }

        return (BadgeProtocol.NormalizeSlots(result), warnings);
    }

    public static List<BadgeMessage> ImportLegacyMessageTxt(string path)
    {
        using var fs = File.OpenRead(path);
        return ImportLegacyMessageTxt(fs);
    }

    public static void ExportLegacyMessageTxt(Stream stream, IReadOnlyList<BadgeMessage> messages)
    {
        var normalized = BadgeProtocol.NormalizeSlots(messages);
        var sb = new StringBuilder();
        foreach (var m in normalized)
        {
            string escaped = BadgeProtocol.SanitizeMessageText(m.Text).Replace("\"", "\"\"");
            int flash = m.Flash ? 1 : 0;
            sb.Append($"\"{escaped}\",\"{m.Speed}\",\"{m.Mode.ToWireName()}\",{flash}\r\n");
        }
        var bytes = Encoding.Latin1.GetBytes(sb.ToString());
        stream.Write(bytes, 0, bytes.Length);
    }

    public static void ExportLegacyMessageTxt(string path, IReadOnlyList<BadgeMessage> messages)
    {
        using var fs = File.Create(path);
        ExportLegacyMessageTxt(fs, messages);
    }

    private static List<string> ParseCsvLine(string line)
    {
        var fields = new List<string>();
        var current = new StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    current.Append(c);
                }
            }
            else if (c == '"')
            {
                inQuotes = true;
            }
            else if (c == ',')
            {
                fields.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }
        fields.Add(current.ToString());
        return fields;
    }
}
