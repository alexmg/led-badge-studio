# LED Badge Studio (7×24)

Cross-platform desktop app built with **AwAUI** (`.awaui` + Tailwind CSS v4 + Shadcn UI) to manage the **7×24 USB Rechargeable LED Scrolling Badge** (Silicon Labs CP2102, `VID_10C4&PID_EA60`) without `SeBadge.exe` or `MSCOMM32.OCX`.

## Run

```powershell
dotnet run
```

Press **F12** (or `Ctrl+Shift+I`) in Debug builds to open AwAUI DevTools.

## Features

- **Auto-detects CP210x serial port** (`VID_10C4&PID_EA60` on Windows via registry lookup; falls back to plain COM port list elsewhere)
- **Live 7×24 blue LED dot-matrix preview** (5×7 bitmap font, `left`/`right`/`up`/`down`/`freeze`, speed `1–8`, `flash`, loop preview, play/pause, simulated brightness preview)
- **All 8 message slots** (up to 255 Latin characters each, speed `1–8`, mode selector, PC-only **Flash** toggle, copy to next slot, clear slot / clear all)
- **Auto-save** to `%AppData%\LcdScroller\messages.json`
- **Preset Load / Save** supporting both `.json` and the legacy `SeBadge.exe` **`MESSAGE.TXT`** CSV format
- **Upload progress bar & Cancel** for the ~18.3 s `1200` baud transfer

## Wire Protocol (extracted from `SeBadge.exe` v2.00)

- **Serial:** `1200` baud, `8N1`, `DTR = true`, `RTS = false`
- **Stream (2,197 bytes total):**
  1. Handshake: `"Hello"` (5 ASCII bytes, no null terminator)
  2. Header (16 bytes): `0x00`, 8 slot config bytes `((speed - 1) * 16) + (flash ? 8 : 0) + mode` (`left=0, right=1, up=2, down=3, freeze=4`), `0x03`, and 6 zero bytes
  3. 8 × 256-byte zero-padded message payloads (ISO-8859-1) using the firmware remap:
     - `0x41..0x5F` (`A`–`_`) → `b - 0x40`
     - `0x01..0x1F` → `b + 0x40`
     - `0x20` (space) → `0x00`
     - Everything else unchanged
  4. Trailer: 128 zero bytes

> Brightness (`100% / 75% / 50% / 25%`) and `LOOP` are controlled on the badge itself (`ENTER` cycles brightness; `UP` opens the menu). Tested on hardware: `LOOP` displays `FREEZE` slots statically for about 3 seconds before advancing to the next slot.
