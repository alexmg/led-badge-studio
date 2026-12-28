# LED Badge Studio

Cross-platform AwAUI desktop utility for programming the 7×24 USB Rechargeable LED Scrolling Badge (Silicon Labs CP2102, `VID_10C4&PID_EA60`).

![LED Badge Studio](docs/led-badge-studio.png)

## Why

The badge ships with a legacy Windows utility (`SeBadge.exe` v2.00) that depends on `MSCOMM32.OCX` and a CD installer. LED Badge Studio speaks the same `1200`-baud serial protocol directly over `System.IO.Ports`, adds a live 7×24 preview using a 5×7 bitmap font, and saves/loads both `.json` and legacy `MESSAGE.TXT` presets.

## Prerequisites

- **.NET 10 SDK** (`net10.0`)
- **7×24 USB Rechargeable LED Scrolling Badge** (Silicon Labs CP2102 bridge, `VID_10C4&PID_EA60`)
- **USB driver (Windows):** CP210x Universal Windows Driver (see below)

### Install the CP210x Universal Windows Driver

Windows 10 (1803+) and Windows 11 require the Silicon Labs VCP driver so the badge appears as a COM port.

1. Download **CP210x Universal Windows Driver** (`.zip`) from the [Silicon Labs CP210x VCP Drivers page](https://www.silabs.com/developers/usb-to-uart-bridge-vcp-drivers?tab=downloads).
2. Right-click the `.zip` archive and select **Extract All...** into a folder. Do not open `silabser.inf` from inside the zip preview.
3. Open the extracted folder, right-click **`silabser.inf`**, and select **Install** (on Windows 11, choose **Show more options** → **Install** if hidden). Approve the UAC prompt.
4. Slide the badge's **ON/OFF** switch to **ON**, connect it over USB, and wait ~10 seconds for Windows to enumerate it.
5. Open **Device Manager** → **Ports (COM & LPT)** and confirm **Silicon Labs CP210x USB to UART Bridge (COMx)** appears.

> On macOS and Linux, LED Badge Studio falls back to plain serial port enumeration without Windows registry VID/PID matching.

## Run

```powershell
dotnet run --project LedBadgeStudio.csproj
```

Build a Release binary without DevTools:

```powershell
dotnet build LedBadgeStudio.slnx -c Release
```

Debug builds open AwAUI DevTools with **F12** or **Ctrl+Shift+I**.

## Usage

1. Power on the badge and plug it into USB. The app polls every 2.5 seconds and auto-selects the CP210x COM port.
2. Edit any of the **8 message slots** (up to 255 ISO-8859-1 characters each):
   - **Scroll mode:** `Left`, `Right`, `Up`, `Down`, or `Freeze` (4 characters fit at once on the 24-column matrix).
   - **Speed:** `1` (slowest) to `8` (fastest).
   - **Flash:** PC-only blink flag (cannot be enabled from the badge's back buttons).
3. Preview the animation in the 7×24 matrix. Toggle **Loop all** to cycle filled slots, or adjust simulated brightness (`100% / 75% / 50% / 25%`).
4. Click **Send to Badge** (or press **Ctrl+Enter**). Full transfer sends 2,197 bytes at `1200` baud (~18.3 seconds). Do not switch off or unplug the badge until the transfer finishes.

### Keyboard Shortcuts

| Shortcut | Action |
|---|---|
| `Alt+1`–`8` | Select slot 1–8 |
| `Space` | Play / pause preview |
| `Ctrl+O` | Load `.json` or legacy `MESSAGE.TXT` preset |
| `Ctrl+S` | Save `.json` or legacy `MESSAGE.TXT` preset |
| `Ctrl+Z` | Undo clear / copy / load (up to 10 steps) |
| `Ctrl+Enter` | Send all 8 slots to badge |
| `Esc` | Cancel active upload or inline confirmation |

### Presets & Auto-Save

- Auto-saves every edit to `%AppData%\LedBadgeStudio\messages.json`.
- If `messages.json` cannot be parsed on startup, the app backs it up to `.bak` (timestamped if one already exists) and loads defaults.
- **Load** and **Save** support both `.json` and legacy `SeBadge.exe` `MESSAGE.TXT` CSV files (`"TEXT","3","left",0`).

## Hardware Controls

Brightness and `LOOP` are controlled on the badge itself, not over USB. Turn the badge off when not in use to preserve battery (up to ~12 hours per charge).

- **ON/OFF switch:** Power badge on or off.
- **ENTER:** Cycle brightness (`100%` → `75%` → `50%` → `25%`).
- **UP:** Open the back-button menu (`SELECT`, `INPUT`, `SPEED`, `LEFT`, `RIGHT`, `UP`, `DOWN`, `FREEZE`, `LOOP`). Press **ENTER** to confirm or **DOWN** to clear.

See [docs/user-guide.md](docs/user-guide.md) for the original manufacturer manual (including back-button character entry).

> **Note vs. original manual:** The original guide states `LOOP` will not run with `FREEZE` active and estimates 5–10 s uploads. On tested hardware, `LOOP` holds `FREEZE` slots for ~3 s before advancing, and a full `1200`-baud upload takes ~18.3 s.

## Wire Protocol

Extracted from `SeBadge.exe` v2.00 (`1200` baud, `8N1`, `DTR = true`, `RTS = false`). Total stream size: **2,197 bytes**.

1. **Handshake (5 bytes):** ASCII `"Hello"` (no null terminator).
2. **Header (16 bytes):** `0x00`, 8 slot config bytes `((speed - 1) * 16) + (flash ? 8 : 0) + mode` (`left=0`, `right=1`, `up=2`, `down=3`, `freeze=4`), `0x03`, and 6 zero bytes.
3. **Payloads (8 × 256 bytes):** ISO-8859-1 bytes zero-padded to 256 bytes (characters outside ISO-8859-1 map to `?`), remapped as:
   - `0x41..0x5F` (`A`–`_`) → `b - 0x40`
   - `0x01..0x1F` → `b + 0x40`
   - `0x20` (space) → `0x00`
   - All other bytes unchanged
4. **Trailer (128 bytes):** Zero bytes.

<!-- TODO: Add license once decided. -->
