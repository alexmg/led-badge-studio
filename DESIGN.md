---
name: LED Badge Studio (7×24)
description: Calm matte hardware-workbench desktop chrome framing one glowing 7×24 blue LED dot-matrix bezel.
colors:
  phosphor-cyan: "#60d5ff"
  ice-rim: "#a5ecff"
  signal-sky: "#38bdf8"
  arc-halo: "#0ea5e9"
  sky-rim: "#7dd3fc"
  cobalt-mid: "#0284c7"
  dim-diode: "#075985"
  active-wash: "rgba(56, 189, 248, 0.12)"
  chassis-slate: "#10151f"
  chassis-deep: "#090d14"
  bezel-seam: "#263244"
  obsidian-screen: "#04070d"
  recess-edge: "#162235"
  unlit-socket: "#101a2a"
  flash-amber-dark: "#fbbf24"
  flash-amber-border-dark: "#d97706"
  flash-amber-wash-dark: "rgba(245, 158, 11, 0.14)"
  flash-amber-light: "#92400e"
  flash-amber-border-light: "#b45309"
  flash-amber-wash-light: "rgba(217, 119, 6, 0.12)"
typography:
  page-title:
    fontFamily: "system-ui, sans-serif"
    fontSize: "1.25rem"
    fontWeight: 600
    lineHeight: 1.4
  panel-title:
    fontFamily: "system-ui, sans-serif"
    fontSize: "0.875rem"
    fontWeight: 600
    lineHeight: 1.4
  body-label:
    fontFamily: "system-ui, sans-serif"
    fontSize: "0.875rem"
    fontWeight: 500
    lineHeight: 1.4
  caption:
    fontFamily: "system-ui, sans-serif"
    fontSize: "0.75rem"
    fontWeight: 400
    lineHeight: 1.33
  status-label:
    fontFamily: "system-ui, sans-serif"
    fontSize: "0.75rem"
    fontWeight: 500
    lineHeight: 1.33
rounded:
  control: "6px"
  row: "8px"
  screen: "10px"
  bezel: "16px"
  dot: "9999px"
spacing:
  led-gap: "4px"
  tight: "6px"
  control-gap: "8px"
  row-gap: "10px"
  panel-gap: "10px"
  window-pad: "12px"
  bezel-pad: "10px 16px"
  screen-pad: "8px 12px"
  row-pad: "4px 10px"
components:
  badge-bezel:
    backgroundColor: "{colors.chassis-slate}"
    rounded: "{rounded.bezel}"
    padding: "{spacing.bezel-pad}"
  badge-screen:
    backgroundColor: "{colors.obsidian-screen}"
    rounded: "{rounded.screen}"
    padding: "{spacing.screen-pad}"
  led-dot:
    backgroundColor: "{colors.unlit-socket}"
    rounded: "{rounded.dot}"
    size: "11px"
  led-dot-100:
    backgroundColor: "{colors.phosphor-cyan}"
    rounded: "{rounded.dot}"
    size: "11px"
  led-dot-75:
    backgroundColor: "{colors.signal-sky}"
    rounded: "{rounded.dot}"
    size: "11px"
  led-dot-50:
    backgroundColor: "{colors.cobalt-mid}"
    rounded: "{rounded.dot}"
    size: "11px"
  led-dot-25:
    backgroundColor: "{colors.dim-diode}"
    rounded: "{rounded.dot}"
    size: "11px"
  slot-row:
    rounded: "{rounded.row}"
    padding: "{spacing.row-pad}"
  slot-row-active:
    backgroundColor: "{colors.active-wash}"
    rounded: "{rounded.row}"
    padding: "{spacing.row-pad}"
  btn-icon:
    size: "15px"
---

# Design System: LED Badge Studio (7×24)

## Overview

**Creative North Star: "The Hardware Workbench"**

Calm, matte instrument chrome steps back so one lit piece of hardware owns the room. Controls are quiet, flat, and neatly boxed like tools lined up on an ESD mat; only the 7×24 badge itself casts light or depth.

The desktop shell inherits its neutral surface, text, border, and destructive semantics from `AwAUI.Shadcn` (`new-york` v4, defaulting to dark mode with a light-mode toggle via the root `.dark` class). Local styling in [Styles/app.css](Styles/app.css) stays deliberately tight—defining only the physical badge housing, recessed LED well, four-step emissive blue diode ramp, active slot highlight, and icon sizing.

**Key Characteristics:**
- Dark-first instrument shell (`AwAUI.Shadcn` `new-york` v4) with a one-click light-mode toggle.
- One focal light source: a realistic 7×24 blue dot-matrix bezel (`168` circular LEDs) rendered inside a shadowed, recessed casing.
- Dense, single-window workbench layout (`1100 × 940`, minimum `960 × 760`) showing ports, live preview, all 8 slots, slot editor, and upload progress with zero tab switching.
- Hairline-bordered controls and compact segmented `ButtonGroup` selectors rather than nested dialogs or decorative cards.

## Colors

A restrained monochrome shell inherited from `AwAUI.Shadcn` surrounds one tight cyan-blue hardware ramp reserved strictly for the physical LED simulation and active-slot focus.

### Primary (Emissive Hardware Ramp)
- **Phosphor Cyan** (`#60d5ff`): Active pixel fill at `100%` simulated brightness, paired with **Ice Rim** (`#a5ecff`) border and **Arc Halo** (`#0ea5e9`) outer bloom.
- **Signal Sky** (`#38bdf8`): Active pixel fill at `75%` brightness, `50%` pixel rim, and the active message slot's crisp `1px` border.
- **Sky Rim** (`#7dd3fc`): Specular ring around `75%` lit pixels.
- **Cobalt Mid** (`#0284c7`): Active pixel fill at `50%` brightness and `25%` pixel rim.
- **Dim Diode** (`#075985`): Lowest visible active pixel fill at `25%` simulated brightness.
- **Active Wash** (`rgba(56, 189, 248, 0.12)`): Subtle cyan tint backing the currently selected slot row without washing out text contrast.

### Neutral (Physical Casing & Matrix Well)
- **Chassis Slate** (`#10151f`) → **Chassis Deep** (`#090d14`): Top-to-bottom vertical gradient forming the molded dark housing around the preview display.
- **Bezel Seam** (`#263244`): Molded `2px` outer rim separating the badge housing from the surrounding card surface.
- **Obsidian Screen** (`#04070d`): Near-black recessed matrix cavity behind the LED array.
- **Recess Edge** (`#162235`): Hairline `1px` border outlining both the inner screen cavity and each unlit LED dot.
- **Unlit Socket** (`#101a2a`): Powered-off LED dot fill so the full `7 × 24` physical grid remains faintly readable.

### Semantic Flag (PC-only Flash Badge)
- **Flash Amber (Dark)** (`#fbbf24` text, `#d97706` border, `rgba(245, 158, 11, 0.14)` wash) and **Flash Amber (Light)** (`#92400e` text, `#b45309` border, `rgba(217, 119, 6, 0.12)` wash): Distinguishes the non-error `F` flag on slot rows from red `--destructive` warnings and errors.

### Inherited Theme Tokens (`AwAUI.Shadcn` Runtime)
Surface chrome, typography, buttons, alerts, switches, and error states consume `AwAUI.Shadcn` CSS custom properties mapped via `@theme inline` in [Styles/app.css](Styles/app.css): `--background`, `--foreground`, `--card`, `--card-foreground`, `--muted`, `--muted-foreground`, `--border`, `--primary`, `--primary-foreground`, `--secondary`, `--secondary-foreground`, and `--destructive`. Because these values are supplied dynamically by `.UseShadcnTheme()` at runtime (in both dark and light modes), this document does not pin static hex overrides for them.

### Named Rules
**The One Light Source Rule.** Emissive cyan-blue glow (`#60d5ff` → `#075985`) belongs solely to active LED pixels and the selected slot edge (`#38bdf8`). Never add glowing buttons, neon cards, or decorative gradients to surrounding chrome.

**The Unlit Grid Rule.** Inactive LED dots never disappear into the cavity—keep them visible in Unlit Socket (`#101a2a`) framed by Recess Edge (`#162235`) so the physical 7×24 resolution stays legible even when text is blank or flashing off.

## Typography

**Display / Body / Label Fonts:** System UI sans inherited from `AwAUI.Shadcn` (no custom font-family loaded in the repository). All hierarchy relies on compact size steps (`12px`–`20px`), weight shifts (`400`–`600`), and muted foreground contrast rather than display theatrics.

### Hierarchy
- **Page Title** (`600`, `20px` / `1.25rem`, line-height `1.4`): Single top-left application heading (`LED Badge Studio`).
- **Panel Title** (`600`, `14px` / `0.875rem`, line-height `1.4`): Section headers such as `Message Slots (1–8)` and `Slot N`.
- **Body & Control Label** (`500`, `14px` / `0.875rem`, line-height `1.4`): Form field labels (`Message text`, `Scroll mode`, `Speed`, `Flash`) and primary button labels.
- **Status Label** (`500`, `12px` / `0.75rem`, line-height `1.33`): Bottom upload status line, switching to `--destructive` on errors.
- **Caption & Readout** (`400`, `12px` / `0.75rem`, line-height `1.33`): Subtitle metadata (`7×24 USB Rechargeable Scrolling Badge · CP210x · 1200 baud 8N1`), preview caption, helper tips, slot text previews, and byte/percentage counters (`2197 B`).

## Layout

The application ships as a single non-scrolling desktop window (`1100 × 940`, minimum `960 × 760`, titled `LED Badge Studio — 7×24`) with `12px` outer padding (`p-3`), `10px` vertical gaps between stacked bands (`gap-2.5`), and `overflow-hidden` at the root so all 8 slots and the full slot editor remain visible simultaneously even at `960 × 760`.

1. **Top Header Band:** Horizontal row pairing title/subtitle on the left with a `224px` (`w-56`) COM port `Select` (`SelectSize.Sm`), `32px` refresh icon button (`ButtonSize.IconSm`), `Load` / `Save` outline buttons (`ButtonSize.Sm`, with `Folder` and `Save` icons), and `32px` theme toggle icon button (`8px` gap). All 5 header controls align flush on a single `32px` centerline.
2. **Live Preview Band:** Full-width `Card` (`py-2`, `gap-1.5`) containing a split toolbar (`7×24 Preview` badge + caption left; `Loop all` switch, `100%/75%/50%/25%` brightness `ButtonGroup`, and `Play/Pause` button right) above the centered hardware bezel and concise hardware note (`ENTER · UP`).
3. **Main Editor Grid:** Flexible horizontal split (`flex flex-1 gap-2.5 min-h-0`) with a fixed `356px` (`.slot-list-panel`) left slot-list `Card` and a flexible right slot-editor `Card`. Inside the preview cavity, `7` rows of `24` circular `11px` dots sit on a `4px` row and column pitch (`8px 12px` screen padding, `10px 16px` bezel padding).
4. **Bottom Upload Band:** Full-width compact `Card` (`py-2`, `gap-4`) pairing the flexible status/progress column (`gap-1.5`, up to 2 wrapped status lines with `title` tooltip, `Unsent`/`Synced` badge, ETA readout) with right-aligned `Undo`, conditional confirmation actions (`Go to slot N`, `Cancel`, `Send anyway`/`Upload blank`), `Cancel` (during upload), and primary `Send to Badge` button.

## Elevation & Depth

All surrounding workbench controls use flat tonal layering with crisp `1px` borders (`--border`) supplied by `AwAUI.Shadcn`. Depth and luminance are reserved exclusively for the centered badge housing and its illuminated pixels.

**Shadow Vocabulary:**
- `bezel-lift`: `0 10px 24px rgba(0, 0, 0, 0.45), inset 0 1px 0 rgba(255, 255, 255, 0.08)` in dark mode and softer `0 6px 18px rgba(15, 23, 42, 0.22), inset 0 1px 0 rgba(255, 255, 255, 0.08)` in light mode — grounds the molded badge bezel without casting a muddy halo on light cards.
- `led-glow-100`: `0 0 8px #0ea5e9, 0 0 16px rgba(56, 189, 248, 0.65)` — full-power cyan phosphor halo around `100%` lit LEDs.
- `led-glow-75`: `0 0 6px rgba(14, 165, 233, 0.8)` — moderated halo at `75%` simulated brightness.
- `led-glow-50`: `0 0 4px rgba(2, 132, 199, 0.65)` — tight glow at `50%` simulated brightness.
- `led-glow-25`: `0 0 2px rgba(7, 89, 133, 0.5)` — faint halo at `25%` simulated brightness.

### Named Rules
**The Flat Surroundings Rule.** Keep cards, toolbars, slot rows, and the upload bar completely shadow-free (aside from `AwAUI.Shadcn` defaults). Elevated drop shadows and outer glows belong strictly on `.badge-bezel` and lit `.led-dot` elements.

## Shapes

Corner radii tighten progressively from outer hardware enclosure to inner micro-elements:
- **Molded bezel:** `16px` radius with a `2px` solid **Bezel Seam** (`#263244`) rim.
- **Recessed matrix screen:** `10px` radius with a `1px` solid **Recess Edge** (`#162235`) border.
- **Message slot rows:** `8px` radius with `4px 10px` padding and a `1px` solid border (`var(--border)` idle, `#38bdf8` active in dark mode / `#0284c7` active in light mode).
- **Inline toggle boxes** (such as the PC-only Flash row): `6px` radius (`rounded-md`) with `1px` `border-border` and `8px 12px` padding.
- **LED dots:** Perfect circles (`9999px` radius, `11px × 11px`) with a `1px` border.
- **Standard UI controls:** `AwAUI.Shadcn` `new-york` defaults for cards, buttons, badges, inputs, switches, selects, alerts, and progress bars.

## Components

- **Header Bar:** Compact instrument strip with left-aligned `role="heading"` title stack and right-aligned `32px`-aligned connection/file/theme controls (`w-56` port selector, `ButtonSize.IconSm` refresh and theme toggles using a smooth cubic-bezier `MoonIcon` in light mode, `ButtonSize.Sm` Load/Save with `Folder`/`Save` icons). Disabled during active serial uploads except theme toggle.
- **Live 7×24 Badge Preview (Signature Component):** Molded dark gradient bezel (`#10151f` → `#090d14`, `10px 16px` padding, `16px` radius) housing a recessed screen (`#04070d`, `8px 12px` padding, `10px` radius) with `168` circular `11px` LED dots on a `4px` pitch. Lit diodes step cleanly across `100%`, `75%`, `50%`, and `25%` brightness classes (`led-on-100` to `led-on-25`) driven by a `ButtonGroup` and hardware note below (`ENTER · UP`).
- **Message Slot Row:** Selectable `8px`-rounded horizontal row (`4px 10px` padding, `10px` gap) displaying a slot index `Badge` (`Default` active / `Secondary` idle), optional `6px` cyan `.slot-playing-dot` when `Loop all` is showing another row, truncated single-line text (`(empty)` in `#475569` on light active rows / muted foreground elsewhere), optional `Destructive` `?` non-Latin badge, optional amber outline `F` flash badge (`.flash-badge`), `S{speed}` outline badge, and scroll-mode outline badge. Active state swaps border to `#38bdf8` (`rgba(56, 189, 248, 0.12)` fill) in dark mode and `#0284c7` (`rgba(2, 132, 199, 0.10)` fill) in light mode. Header includes inline `Clear all` confirmation (`[Cancel] [Confirm]`).
- **Slot Editor Controls:** Vertical form stack (`gap-2`) featuring a `resize-none` multiline `Textarea` (`min-h-14 max-h-28`, capped at `255` chars, live character counter badge turning `Destructive` at `≥240`), segmented `ButtonGroup` selectors for Scroll Mode (`Left`, `Right`, `Up`, `Down`, `Freeze` with matching Lucide chevrons and `Square`) and Speed (`1`–`8`), a hairline-bordered Flash `Switch` row clarifying PC-only behavior, `Copy to slot N` / `Overwrite slot N` + `Clear slot` (`Trash2`, disabled when blank/default), and a muted single-line keyboard shortcut legend.
- **Bottom Upload Bar:** Persistent footer card uniting status messaging (up to 2 wrapped lines with `title` tooltip, `role="status"`/`role="alert"`, amber `.status-warning` for confirmations/cancels, optional `Unsent` or cyan `.synced-badge` `Synced` badge), percentage + byte counter (`{bytes} / 2197 B` plus live ETA during upload), horizontal `Progress` bar (`aria-label="Badge upload progress"`), 10-step `Undo` button with tooltip, inline `PendingSendConfirm` actions (`Go to slot N`, `Cancel`, `Send anyway`/`Upload blank`), conditional `Cancel` outline button during transfers, and primary `Send to Badge` button (showing a `14px` `Spinner` and `Sending...` while active, `ArrowRight` when idle).
- **Icons & App Icon:** Inline Lucide SVG documents sized consistently at `15px × 15px` (`.btn-icon`, `aria-hidden="true"`). Upload spinner uses `14px × 14px` (`size-3.5`). Application icon lives in [Assets/app.svg](Assets/app.svg), [Assets/app.png](Assets/app.png), and multi-resolution [Assets/app.ico](Assets/app.ico) (embedded `7×9` glowing blue dot-matrix trailing chevron inside a chamfered dark hardware casing).

## Do's and Don'ts

### Do:
- **Do** restrict emissive cyan-blue glow shadows (`#60d5ff` → `#075985`) to lit LED dots and the active slot row highlight (`#38bdf8`).
- **Do** keep unlit LED dots visible in `#101a2a` with a `#162235` border so the 7×24 matrix geometry always reads clearly.
- **Do** rely on `AwAUI.Shadcn` semantic tokens (`--background`, `--card`, `--border`, `--muted-foreground`, `--destructive`) so dark and light mode stay synchronized.
- **Do** preserve compact `ButtonGroup` segments for discrete hardware settings (`Left`/`Right`/`Up`/`Down`/`Freeze`, Speed `1`–`8`, Brightness `100%`–`25%`).
- **Do** pair preview-only or hardware-caveat controls with concise inline captions or alerts (`Brightness preview only`, PC-only Flash, `Freeze` ~3 s hold in loop, non-Latin `?` mapping).
- **Do** keep `15px × 15px` sizing (`.btn-icon`) on inline Lucide button icons for crisp visual weight beside `12px`–`14px` labels.

### Don't:
- **Don't** add glowing borders, neon fills, or decorative gradients to header buttons, cards, or the upload bar—the badge preview is the single light source.
- **Don't** hardcode dark-only surface hex colors onto UI chrome outside `.badge-bezel`, `.badge-screen`, and `.led-dot`, or the light-mode toggle breaks.
- **Don't** drop the top-level `overflow-hidden` / inner `min-h-0 overflow-y-auto` scroll split and let the upload bar or preview scroll off screen.
- **Don't** hide empty slots behind collapsible panels or tabs—all 8 slots (`1`–`8`) stay scannable together in the left column.
