using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace LedBadgeStudio;

/// <summary>
/// Implements the exact wire protocol extracted from SeBadge.exe (Ver 2.00)
/// for the 7x24 USB Rechargeable LED Scrolling Badge (Silicon Labs CP2102).
/// </summary>
public static class BadgeProtocol
{
    public const int BaudRate = 1200;
    public const int SlotCount = 8;
    public const int MaxMessageLength = 255;
    public const int SlotPayloadSize = 256;
    public const int HeaderSize = 16;
    public const int TrailerSize = 128;
    public const int DisplayRows = 7;
    public const int DisplayCols = 24;

    public static readonly byte[] Handshake = Encoding.ASCII.GetBytes("Hello");
    public static readonly int TotalBytes =
        Handshake.Length + HeaderSize + (SlotCount * SlotPayloadSize) + TrailerSize;

    /// <summary>
    /// Exact character remap from SeBadge.exe (0x40a39f..0x40a44a):
    ///   0x41..0x5F ('A'..'_') -> b - 0x40 (0x01..0x1F)
    ///   0x01..0x1F            -> b + 0x40 (0x41..0x5F)
    ///   0x20 (' ')            -> 0x00
    ///   everything else       -> unchanged
    /// </summary>
    public static byte EncodeChar(byte b)
    {
        if (b > 0x40 && b < 0x60)
            return (byte)(b - 0x40);
        if (b > 0x00 && b < 0x20)
            return (byte)(b + 0x40);
        if (b == 0x20)
            return 0x00;
        return b;
    }

    public static byte DecodeChar(byte b)
    {
        if (b == 0x00)
            return 0x20;
        if (b > 0x00 && b < 0x20)
            return (byte)(b + 0x40);
        if (b > 0x40 && b < 0x60)
            return (byte)(b - 0x40);
        return b;
    }

    public static byte EncodeSlotConfig(BadgeMessage message)
    {
        int speed = Math.Clamp(message.Speed, 1, 8);
        int flash = message.Flash ? 8 : 0;
        int mode = (int)message.Mode;
        return (byte)(((speed - 1) * 16) + flash + mode);
    }

    public static byte[] BuildHeader(IReadOnlyList<BadgeMessage> messages)
    {
        if (messages.Count != SlotCount)
            throw new ArgumentException($"Expected {SlotCount} message slots.", nameof(messages));

        var header = new byte[HeaderSize];
        header[0] = 0x00;
        for (int i = 0; i < SlotCount; i++)
            header[i + 1] = EncodeSlotConfig(messages[i]);
        header[9] = 0x03;
        return header;
    }

    public static string SanitizeMessageText(string? text) =>
        SanitizeMessageText(text, out _, out _);

    public static string SanitizeMessageText(string? text, out bool hadControlChars, out bool wasTruncated)
    {
        hadControlChars = false;
        wasTruncated = false;
        if (string.IsNullOrEmpty(text))
            return string.Empty;

        var sb = new StringBuilder(Math.Min(text.Length, MaxMessageLength));
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (c == '\r')
            {
                hadControlChars = true;
                if (i + 1 < text.Length && text[i + 1] == '\n')
                    i++;
                sb.Append(' ');
            }
            else if (c == '\n' || c == '\t')
            {
                hadControlChars = true;
                sb.Append(' ');
            }
            else if (c < 0x20 || (c >= 0x7F && c <= 0x9F))
            {
                hadControlChars = true;
            }
            else
            {
                sb.Append(c);
            }
        }

        if (sb.Length > MaxMessageLength)
        {
            wasTruncated = true;
            return sb.ToString(0, MaxMessageLength);
        }

        return sb.ToString();
    }

    public static byte[] BuildSlotPayload(string text)
    {
        var payload = new byte[SlotPayloadSize];
        string sanitized = SanitizeMessageText(text);
        if (string.IsNullOrEmpty(sanitized))
            return payload;

        var raw = Encoding.Latin1.GetBytes(sanitized);
        int len = Math.Min(MaxMessageLength, raw.Length);
        for (int i = 0; i < len; i++)
            payload[i] = EncodeChar(raw[i]);
        return payload;
    }

    public static List<BadgeMessage> NormalizeSlots(IReadOnlyList<BadgeMessage> messages)
    {
        var list = new List<BadgeMessage>(SlotCount);
        for (int i = 0; i < SlotCount; i++)
        {
            var m = messages.FirstOrDefault(x => x.Slot == i + 1)
                ?? (i < messages.Count ? messages[i] : null);
            list.Add(m is null
                ? new BadgeMessage(i + 1, string.Empty, 3, ScrollMode.Left, false)
                : m with
                {
                    Slot = i + 1,
                    Text = SanitizeMessageText(m.Text),
                    Speed = Math.Clamp(m.Speed, 1, 8),
                });
        }
        return list;
    }

    public static IReadOnlyList<SerialPortOption> ListPorts()
    {
        var cp210xPorts = FindCp210xPorts();
        var names = SerialPort.GetPortNames()
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(GetPortSortKey)
            .ThenBy(n => n, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        return names.Select(name =>
        {
            bool isCp210x = cp210xPorts.Contains(name);
            string label = isCp210x ? $"{name} (CP210x Badge)" : name;
            return new SerialPortOption(name, label, isCp210x);
        }).ToArray();
    }

    private static int GetPortSortKey(string portName)
    {
        if (portName.StartsWith("COM", StringComparison.OrdinalIgnoreCase) &&
            int.TryParse(portName[3..], out int num))
            return num;
        return int.MaxValue;
    }

    private static HashSet<string> FindCp210xPorts()
    {
        var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (!OperatingSystem.IsWindows())
            return result;

        try
        {
            using var root = Registry.LocalMachine.OpenSubKey(
                @"SYSTEM\CurrentControlSet\Enum\USB\VID_10C4&PID_EA60");
            if (root is null)
                return result;

            foreach (var instance in root.GetSubKeyNames())
            {
                using var paramKey = root.OpenSubKey($@"{instance}\Device Parameters");
                var portName = paramKey?.GetValue("PortName") as string;
                if (!string.IsNullOrWhiteSpace(portName))
                    result.Add(portName.Trim());
            }
        }
        catch
        {
            // Registry enumeration is best-effort; plain port list still works.
        }

        return result;
    }

    public static Task SendAsync(
        string portName,
        IReadOnlyList<BadgeMessage> messages,
        IProgress<UploadProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var normalized = NormalizeSlots(messages);
        return Task.Run(() => SendCore(portName, normalized, progress, cancellationToken), cancellationToken);
    }

    private static void SendCore(
        string portName,
        IReadOnlyList<BadgeMessage> messages,
        IProgress<UploadProgress>? progress,
        CancellationToken cancellationToken)
    {
        using var port = new SerialPort(portName, BaudRate, Parity.None, 8, StopBits.One)
        {
            DtrEnable = true,
            RtsEnable = false,
            Handshake = System.IO.Ports.Handshake.None,
            WriteTimeout = 10000,
            ReadTimeout = 500,
        };

        port.Open();
        port.DiscardInBuffer();
        port.DiscardOutBuffer();

        const double bytesPerSecond = BaudRate / 10.0; // 8N1 = 10 bits per byte
        var sw = Stopwatch.StartNew();
        int sent = 0;
        int maxReported = 0;

        void ReportCurrent()
        {
            int byWireClock = (int)(sw.Elapsed.TotalSeconds * bytesPerSecond);
            int byBuffer = Math.Max(0, sent - port.BytesToWrite);
            // The CP2102 accepts early writes into its USB/driver FIFO immediately (making
            // BytesToWrite momentarily read 0), so cap by the 1200-baud wire clock and clamp
            // monotonically so progress never jumps ahead or backwards.
            int estimated = Math.Min(byBuffer, byWireClock);
            if (estimated > maxReported)
                maxReported = estimated;
            int clamped = Math.Min(maxReported, TotalBytes - 1);
            progress?.Report(new UploadProgress(clamped, TotalBytes, StageForOffset(clamped)));
        }

        void WriteChunk(byte[] data)
        {
            cancellationToken.ThrowIfCancellationRequested();
            port.Write(data, 0, data.Length);
            sent += data.Length;

            while (port.BytesToWrite > 0)
            {
                cancellationToken.ThrowIfCancellationRequested();
                ReportCurrent();
                Thread.Sleep(50);
            }

            ReportCurrent();
        }

        WriteChunk(Handshake);
        WriteChunk(BuildHeader(messages));

        for (int i = 0; i < SlotCount; i++)
        {
            WriteChunk(BuildSlotPayload(messages[i].Text));
        }

        WriteChunk(new byte[TrailerSize]);

        // Wait smoothly until the estimated wire transfer finishes (CP2102 can return
        // BytesToWrite == 0 while the final bytes are still draining out of its FIFO).
        while (maxReported < TotalBytes - 1 && sw.Elapsed.TotalSeconds * bytesPerSecond < TotalBytes)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ReportCurrent();
            Thread.Sleep(50);
        }

        Thread.Sleep(250);
        progress?.Report(new UploadProgress(TotalBytes, TotalBytes, "Done"));
    }

    private static string StageForOffset(int offset)
    {
        if (offset < Handshake.Length)
            return "Sending handshake...";
        int afterHeader = Handshake.Length + HeaderSize;
        if (offset < afterHeader)
            return "Sending configuration header...";
        int afterSlots = afterHeader + (SlotCount * SlotPayloadSize);
        if (offset < afterSlots)
        {
            int slot = ((offset - afterHeader) / SlotPayloadSize) + 1;
            return $"Sending slot {slot} of {SlotCount}...";
        }
        if (offset < TotalBytes)
            return "Finalizing...";
        return "Done";
    }
}
