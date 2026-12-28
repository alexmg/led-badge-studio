using System;
using System.Collections.Generic;
using System.Linq;

namespace LedBadgeStudio;

/// <summary>
/// Produces live 7x24 dot-matrix preview frames matching the badge's modes, speeds, and flash flag.
/// </summary>
public sealed class BadgeAnimator
{
    public const int Rows = BadgeProtocol.DisplayRows; // 7
    public const int Cols = BadgeProtocol.DisplayCols; // 24
    public static readonly TimeSpan FreezeHoldDuration = TimeSpan.FromSeconds(3);

    private int _step;
    private int _activeLoopIndex;
    private int _blinkTick;
    private bool _seedVisibleOnNextFrame = true;
    private string _lastKey = string.Empty;
    private byte[] _cachedCols = [];

    public bool FlashVisible { get; private set; } = true;

    public static TimeSpan GetIntervalForSpeed(int speed) => Math.Clamp(speed, 1, 8) switch
    {
        1 => TimeSpan.FromMilliseconds(220),
        2 => TimeSpan.FromMilliseconds(175),
        3 => TimeSpan.FromMilliseconds(140),
        4 => TimeSpan.FromMilliseconds(110),
        5 => TimeSpan.FromMilliseconds(85),
        6 => TimeSpan.FromMilliseconds(65),
        7 => TimeSpan.FromMilliseconds(48),
        _ => TimeSpan.FromMilliseconds(35),
    };

    public void Reset()
    {
        _step = 0;
        _activeLoopIndex = 0;
        _blinkTick = 0;
        _seedVisibleOnNextFrame = true;
        FlashVisible = true;
    }

    public void FocusSlot(IReadOnlyList<BadgeMessage> slots, int slotNumber)
    {
        _step = 0;
        _blinkTick = 0;
        _seedVisibleOnNextFrame = true;
        FlashVisible = true;

        var nonEmpty = slots.Where(s => !string.IsNullOrEmpty(s.Text)).ToList();
        int idx = nonEmpty.FindIndex(s => s.Slot == slotNumber);
        _activeLoopIndex = idx >= 0 ? idx : 0;
    }

    private static int InitialStepForMode(ScrollMode mode, int totalCols)
    {
        if (totalCols <= 0)
            return 0;

        return mode switch
        {
            ScrollMode.Left => totalCols < Cols ? Cols - ((Cols - totalCols) / 2) : Cols,
            ScrollMode.Right => totalCols < Cols ? (totalCols - 1) + ((Cols - totalCols) / 2) : totalCols - 1,
            ScrollMode.Up => Rows * 2,
            ScrollMode.Down => Rows * 2,
            _ => 0,
        };
    }

    public BadgeMessage GetCurrentMessage(IReadOnlyList<BadgeMessage> slots, int selectedSlot, bool loopAll)
    {
        if (!loopAll)
            return slots.FirstOrDefault(s => s.Slot == selectedSlot) ?? slots[0];

        var nonEmpty = slots.Where(s => !string.IsNullOrEmpty(s.Text)).ToList();
        if (nonEmpty.Count == 0)
            return slots.FirstOrDefault(s => s.Slot == selectedSlot) ?? slots[0];

        if (_activeLoopIndex >= nonEmpty.Count)
            _activeLoopIndex = 0;
        return nonEmpty[_activeLoopIndex];
    }

    /// <summary>
    /// Returns a 7x24 boolean grid (row-major: index = row * 24 + col) and advances the animation.
    /// </summary>
    public bool[] NextFrame(IReadOnlyList<BadgeMessage> slots, int selectedSlot, bool loopAll, bool advance)
    {
        var msg = GetCurrentMessage(slots, selectedSlot, loopAll);
        string key = $"{msg.Slot}|{(int)msg.Mode}|{msg.Text}";
        if (key != _lastKey)
        {
            _lastKey = key;
            _cachedCols = Font5x7.RenderColumns(msg.Text);
            _step = advance ? 0 : InitialStepForMode(msg.Mode, _cachedCols.Length);
            _seedVisibleOnNextFrame = false;
            _blinkTick = 0;
            FlashVisible = true;
        }
        else if (_seedVisibleOnNextFrame)
        {
            _step = InitialStepForMode(msg.Mode, _cachedCols.Length);
            _seedVisibleOnNextFrame = false;
        }

        if (advance)
        {
            _blinkTick++;
            if (_blinkTick % 4 == 0)
                FlashVisible = !FlashVisible;
        }

        var grid = new bool[Rows * Cols];
        bool hideForFlash = msg.Flash && !FlashVisible;

        if (!hideForFlash && _cachedCols.Length > 0)
        {
            int totalCols = _cachedCols.Length;
            switch (msg.Mode)
            {
                case ScrollMode.Freeze:
                {
                    int startX = Math.Max(0, (Cols - totalCols) / 2);
                    for (int x = 0; x < Math.Min(Cols, totalCols); x++)
                    {
                        byte colBits = _cachedCols[x];
                        for (int r = 0; r < Rows; r++)
                        {
                            if (((colBits >> r) & 1) != 0)
                                grid[r * Cols + startX + x] = true;
                        }
                    }
                    if (advance)
                    {
                        _step++;
                        int holdTicks = Math.Max(1, (int)Math.Round(
                            FreezeHoldDuration.TotalMilliseconds / GetIntervalForSpeed(msg.Speed).TotalMilliseconds));
                        if (loopAll && _step >= holdTicks)
                            AdvanceLoop(slots);
                    }
                    break;
                }

                case ScrollMode.Left:
                {
                    int cycle = totalCols + Cols;
                    int offset = _step % cycle;
                    for (int screenX = 0; screenX < Cols; screenX++)
                    {
                        int srcX = screenX + offset - Cols;
                        if (srcX < 0 || srcX >= totalCols)
                            continue;
                        byte colBits = _cachedCols[srcX];
                        for (int r = 0; r < Rows; r++)
                        {
                            if (((colBits >> r) & 1) != 0)
                                grid[r * Cols + screenX] = true;
                        }
                    }
                    if (advance)
                    {
                        _step++;
                        if (_step >= cycle)
                        {
                            _step = 0;
                            if (loopAll) AdvanceLoop(slots);
                        }
                    }
                    break;
                }

                case ScrollMode.Right:
                {
                    int cycle = totalCols + Cols;
                    int offset = _step % cycle;
                    for (int screenX = 0; screenX < Cols; screenX++)
                    {
                        int srcX = totalCols - 1 - offset + screenX;
                        if (srcX < 0 || srcX >= totalCols)
                            continue;
                        byte colBits = _cachedCols[srcX];
                        for (int r = 0; r < Rows; r++)
                        {
                            if (((colBits >> r) & 1) != 0)
                                grid[r * Cols + screenX] = true;
                        }
                    }
                    if (advance)
                    {
                        _step++;
                        if (_step >= cycle)
                        {
                            _step = 0;
                            if (loopAll) AdvanceLoop(slots);
                        }
                    }
                    break;
                }

                case ScrollMode.Up:
                {
                    int cycle = Rows * 2;
                    int shift = (_step / 2) % cycle;
                    int yOffset = Rows - shift; // starts below, scrolls up past top
                    RenderVertical(_cachedCols, grid, yOffset);
                    if (advance)
                    {
                        _step++;
                        if (_step >= cycle * 2)
                        {
                            _step = 0;
                            if (loopAll) AdvanceLoop(slots);
                        }
                    }
                    break;
                }

                case ScrollMode.Down:
                {
                    int cycle = Rows * 2;
                    int shift = (_step / 2) % cycle;
                    int yOffset = shift - Rows; // starts above, scrolls down past bottom
                    RenderVertical(_cachedCols, grid, yOffset);
                    if (advance)
                    {
                        _step++;
                        if (_step >= cycle * 2)
                        {
                            _step = 0;
                            if (loopAll) AdvanceLoop(slots);
                        }
                    }
                    break;
                }
            }
        }
        else if (advance && _cachedCols.Length == 0 && loopAll)
        {
            AdvanceLoop(slots);
        }

        return grid;
    }

    private void AdvanceLoop(IReadOnlyList<BadgeMessage> slots)
    {
        int count = slots.Count(s => !string.IsNullOrEmpty(s.Text));
        if (count > 0)
            _activeLoopIndex = (_activeLoopIndex + 1) % count;
    }

    private static void RenderVertical(byte[] cols, bool[] grid, int yOffset)
    {
        int totalCols = cols.Length;
        int startX = Math.Max(0, (Cols - totalCols) / 2);
        for (int x = 0; x < Math.Min(Cols, totalCols); x++)
        {
            byte colBits = cols[x];
            for (int srcR = 0; srcR < Rows; srcR++)
            {
                if (((colBits >> srcR) & 1) == 0)
                    continue;
                int dstR = srcR + yOffset;
                if (dstR >= 0 && dstR < Rows)
                    grid[dstR * Cols + startX + x] = true;
            }
        }
    }
}
