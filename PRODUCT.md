# Product

<!-- impeccable:product-schema 1 -->

## Platform

web

*(Schema value retained for Impeccable tooling; the shipped app is a native AwAUI desktop `WinExe`.)*

## Users

The owner personally, managing their own 7×24 USB Rechargeable LED Scrolling Badge (Silicon Labs CP2102). Opened directly when updating scrolling messages, testing timing/modes before uploading, or saving/reloading presets.

## Product Purpose

Provide a reliable, modern replacement for legacy `SeBadge.exe` (v2.00) with zero `MSCOMM32.OCX` or legacy Windows hassle, paired with an accurate live 7×24 dot-matrix preview. Success means editing, previewing, saving, and uploading all 8 badge message slots reliably over USB serial.

## Positioning

Speaks the exact `SeBadge.exe` v2.00 wire protocol directly over `System.IO.Ports` with an accurate 7×24 bitmap preview (5×7 font, all 5 scroll modes, speed 1–8, and PC-only flash), eliminating the need for `SeBadge.exe` or `MSCOMM32.OCX`.

## Operating Context

- Desktop utility built with AwAUI (`net10.0`, `WinExe`) and run via `dotnet run`.
- Connects over USB to the Silicon Labs CP2102 serial bridge (`VID_10C4&PID_EA60`) at `1200` baud, `8N1`, `DTR = true`, `RTS = false`.
- Full upload transfers 2,197 bytes (~18.3 seconds) with monotonic progress reporting and cancellation.
- Hardware controls brightness (`100% / 75% / 50% / 25%`) and `LOOP` on the badge itself (`ENTER` cycles brightness; `UP` opens the menu). Tested on hardware: `LOOP` displays `FREEZE` slots statically for about 3 seconds before advancing to the next slot.

## Capabilities and Constraints

- **Hardware scope:** Strictly the 7×24 blue USB Rechargeable LED Scrolling Badge (CP2102, `VID_10C4&PID_EA60`). Other badge sizes, colors, or protocols are out of scope.
- **Cross-platform:** Maintaining cross-platform desktop support (Windows, macOS, Linux via AwAUI) is desirable, though not a hard blocker. CP210x auto-detection uses the Windows registry and falls back to plain serial port enumeration elsewhere.
- **Wire protocol & compatibility:** Must preserve the exact `SeBadge.exe` v2.00 framing (`"Hello"` handshake, 16-byte header, 8 × 256-byte ISO-8859-1 remapped payloads, 128-byte zero trailer) and legacy `MESSAGE.TXT` CSV import/export compatibility.
- **Message slots:** 8 slots, up to 255 ISO-8859-1 Latin characters each (non-Latin characters cannot be encoded on the badge and map to `?`), modes `Left`/`Right`/`Up`/`Down`/`Freeze`, speed `1–8`, and PC-only `Flash` toggle (cannot be set from the badge's back buttons).
- **Persistence:** Auto-saves to `%AppData%\LedBadgeStudio\messages.json` and supports loading/saving `.json` and legacy `MESSAGE.TXT` presets.
- **Current working UI:** Single desktop window (`LED Badge Studio — 7×24`) with port picker, live preview controls (loop preview, brightness preview, play/pause), 8-slot list, slot editor, copy-to-next/clear actions, and bottom upload bar.
- **Non-requirements:** No NativeAOT requirement, no naming or branding constraints, and no specific accessibility standard requirements.

## Evidence on Hand

- App source and protocol documentation: [README.md](README.md), [BadgeProtocol.cs](BadgeProtocol.cs), [BadgeModels.cs](BadgeModels.cs), [BadgeStorage.cs](BadgeStorage.cs), [BadgeAnimator.cs](BadgeAnimator.cs), [Font5x7.cs](Font5x7.cs), [MainPage.awaui](MainPage.awaui), [Program.cs](Program.cs), [Styles/app.css](Styles/app.css).
- Verified wire protocol details extracted from `SeBadge.exe` v2.00 (documented in [README.md](README.md) and [BadgeProtocol.cs](BadgeProtocol.cs)).
- No external testimonials, hardware photos, benchmarks, or marketing assets exist in the repository (do not fabricate).

## Product Principles

- **Protocol fidelity first:** Every upload byte and character remap matches `SeBadge.exe` v2.00 exactly; never silently alter wire behavior.
- **Honest hardware preview:** Simulate what the physical 7×24 badge actually shows, and distinguish PC-only controls (`Flash`) or preview-only settings (`Brightness`) from hardware-managed state.
- **Zero-hassle personal utility:** Keep startup, port selection, editing, auto-save, and upload straightforward with no legacy runtime dependencies.
- **Stay focused on this badge:** Build strictly for the 7×24 CP2102 hardware rather than generalizing for hypothetical devices.
