using System;
using System.Collections.Generic;

namespace LedBadgeStudio;

public enum ScrollMode
{
    Left = 0,
    Right = 1,
    Up = 2,
    Down = 3,
    Freeze = 4,
}

public static class ScrollModeExtensions
{
    public static readonly IReadOnlyList<ScrollMode> All =
    [
        ScrollMode.Left,
        ScrollMode.Right,
        ScrollMode.Up,
        ScrollMode.Down,
        ScrollMode.Freeze,
    ];

    public static string ToWireName(this ScrollMode mode) => mode switch
    {
        ScrollMode.Left => "left",
        ScrollMode.Right => "right",
        ScrollMode.Up => "up",
        ScrollMode.Down => "down",
        ScrollMode.Freeze => "freeze",
        _ => "left",
    };

    public static string ToDisplayName(this ScrollMode mode) => mode switch
    {
        ScrollMode.Left => "Left",
        ScrollMode.Right => "Right",
        ScrollMode.Up => "Up",
        ScrollMode.Down => "Down",
        ScrollMode.Freeze => "Freeze",
        _ => "Left",
    };

    public static ScrollMode Parse(string? value) =>
        (value ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "left" => ScrollMode.Left,
            "right" => ScrollMode.Right,
            "up" => ScrollMode.Up,
            "down" => ScrollMode.Down,
            "freeze" => ScrollMode.Freeze,
            _ => ScrollMode.Left,
        };
}

public sealed record BadgeMessage(
    int Slot,
    string Text,
    int Speed = 3,
    ScrollMode Mode = ScrollMode.Left,
    bool Flash = false);

public sealed record SerialPortOption(string PortName, string Label, bool IsCp210x);

public sealed record UploadProgress(int BytesSent, int TotalBytes, string Stage)
{
    public double Fraction => TotalBytes <= 0 ? 0 : Math.Clamp((double)BytesSent / TotalBytes, 0, 1);
    public int Percent => (int)Math.Round(Fraction * 100);
}
