using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace LcdScroller;

public static class BadgeStorage
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    public static string DefaultPresetsPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "LcdScroller",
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
    public static List<BadgeMessage> ImportLegacyMessageTxt(Stream stream)
    {
        using var reader = new StreamReader(stream, Encoding.Latin1, leaveOpen: true);
        var lines = new List<string>();
        while (reader.ReadLine() is { } line)
            lines.Add(line);

        var result = new List<BadgeMessage>(BadgeProtocol.SlotCount);
        for (int i = 0; i < BadgeProtocol.SlotCount; i++)
        {
            if (i >= lines.Count || string.IsNullOrWhiteSpace(lines[i]))
            {
                result.Add(new BadgeMessage(i + 1, string.Empty, 3, ScrollMode.Left, false));
                continue;
            }

            var parts = ParseCsvLine(lines[i]);
            string text = parts.Count > 0 ? parts[0] : string.Empty;
            int speed = parts.Count > 1 && int.TryParse(parts[1], out int s) ? Math.Clamp(s, 1, 8) : 3;
            ScrollMode mode = parts.Count > 2 ? ScrollModeExtensions.Parse(parts[2]) : ScrollMode.Left;
            bool flash = parts.Count > 3 && (parts[3].Trim() == "1" || string.Equals(parts[3].Trim(), "true", StringComparison.OrdinalIgnoreCase));
            result.Add(new BadgeMessage(i + 1, text, speed, mode, flash));
        }
        return BadgeProtocol.NormalizeSlots(result);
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
            string escaped = m.Text.Replace("\"", "\"\"");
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
