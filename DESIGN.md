---
name: HomeNet Panel
description: Local dashboard for a home network behind a Starlink router; devices orbit the router like a small solar system.
colors:
  graphite: "#2b2d31"
  silver: "#d9dadc"
  signal-yellow: "#ffc93c"
  signal-yellow-hover: "#ffd45f"
  frame: "#1f2023"
  raised: "#33353a"
  raised-2: "#3a3d42"
  line: "#3d4046"
  line-strong: "#50535a"
  text-2: "#b0b2b7"
  text-3: "#9a9da3"
  on-light: "#1f2023"
  signal-soft: "rgb(255 201 60 / .12)"
  signal-line: "rgb(255 201 60 / .38)"
typography:
  display:
    fontFamily: "Hanken Grotesk, system-ui, sans-serif"
    fontSize: "28px"
    fontWeight: 650
    lineHeight: 1.15
    letterSpacing: "-0.02em"
    fontFeature: "\"tnum\" 1"
  headline:
    fontFamily: "Hanken Grotesk, system-ui, sans-serif"
    fontSize: "22px"
    fontWeight: 650
    lineHeight: 1.2
    letterSpacing: "-0.015em"
  title:
    fontFamily: "Hanken Grotesk, system-ui, sans-serif"
    fontSize: "15px"
    fontWeight: 650
    lineHeight: 1.45
  body:
    fontFamily: "Hanken Grotesk, system-ui, sans-serif"
    fontSize: "14px"
    fontWeight: 400
    lineHeight: 1.45
  body-sm:
    fontFamily: "Hanken Grotesk, system-ui, sans-serif"
    fontSize: "13px"
    fontWeight: 400
    lineHeight: 1.45
  label:
    fontFamily: "Hanken Grotesk, system-ui, sans-serif"
    fontSize: "12px"
    fontWeight: 500
    lineHeight: 1.45
rounded:
  sheet: "40px"
  panel: "20px"
  control: "10px"
  sheet-fallback: "32px"
  panel-fallback: "16px"
  control-fallback: "8px"
  pill: "999px"
spacing:
  s-1: "4px"
  s-2: "8px"
  s-3: "12px"
  s-4: "16px"
  s-5: "24px"
  s-6: "32px"
  s-7: "48px"
components:
  button-primary:
    backgroundColor: "{colors.signal-yellow}"
    textColor: "{colors.on-light}"
    rounded: "{rounded.control}"
    padding: "0 16px"
    height: "38px"
  button-primary-hover:
    backgroundColor: "{colors.signal-yellow-hover}"
  button-secondary:
    backgroundColor: "transparent"
    textColor: "{colors.silver}"
    rounded: "{rounded.control}"
    padding: "0 16px"
    height: "38px"
  button-secondary-hover:
    backgroundColor: "{colors.raised}"
  button-quiet:
    backgroundColor: "transparent"
    textColor: "{colors.text-2}"
    rounded: "{rounded.control}"
    padding: "0 12px"
    height: "38px"
  input:
    backgroundColor: "{colors.frame}"
    textColor: "{colors.silver}"
    rounded: "{rounded.control}"
    padding: "0 12px"
    height: "38px"
  nav-item:
    backgroundColor: "transparent"
    textColor: "{colors.text-2}"
    rounded: "{rounded.control}"
    padding: "0 12px"
    height: "38px"
  nav-item-active:
    backgroundColor: "{colors.graphite}"
    textColor: "{colors.silver}"
  panel:
    backgroundColor: "{colors.graphite}"
    rounded: "{rounded.panel}"
    padding: "16px"
  sheet:
    backgroundColor: "{colors.graphite}"
    rounded: "{rounded.sheet}"
    padding: "24px"
  tag:
    backgroundColor: "transparent"
    textColor: "{colors.text-2}"
    typography: "{typography.label}"
    rounded: "{rounded.pill}"
    padding: "0 8px"
    height: "24px"
  tag-unknown:
    backgroundColor: "{colors.signal-soft}"
    textColor: "{colors.signal-yellow}"
  segmented-option-active:
    backgroundColor: "{colors.raised-2}"
    textColor: "{colors.silver}"
    rounded: "{rounded.control}"
    padding: "0 12px"
    height: "30px"
  device-node:
    backgroundColor: "{colors.raised}"
    textColor: "{colors.silver}"
    rounded: "{rounded.pill}"
    size: "52px"
  device-node-hub:
    backgroundColor: "{colors.silver}"
    textColor: "{colors.on-light}"
    rounded: "{rounded.pill}"
    size: "76px"
---

# Design System: HomeNet Panel

## Overview

**Creative North Star: "The Quiet Orbit"**

The home network is a small solar system. The router sits at the centre, every device circles it on the ring of its connection (LAN, 5 GHz, 2.4 GHz), and the whole interface is the calm night sky around that picture: graphite ground, silver type and hairlines, and one warm yellow that appears only when the owner has to act or when something unknown has entered the orbit. The panel is a tool for one person at a desktop PC who leaves it open in a tab, so it stays dense, legible and still; nothing moves or glows to earn attention.

Structure is a darker frame holding a single inset work sheet. Everything nested inside that sheet (panels, then controls) follows one concentric radius rule, and rounded surfaces use squircle corners where the browser supports them. Depth comes from tonal steps of graphite and 1px hairlines, not from shadows. Round device discs with one stroke icon each are the recurring figure, on the graph, in the device table, in the ranking and in the alert list.

The owner pinned the palette, the radius rule, the squircle corners and the graph page. Confirmed rejections: purple or indigo accents, emojis, glow, glass cards, gradient buttons, green/red traffic-light status colours, and the category default of a grey admin table with a blue accent and a donut chart.

**Key Characteristics:**
- Dark only (`color-scheme: dark`): graphite sheet inside a darker frame.
- Two main colours, Graphite and Silver; Yellow is a rationed signal.
- Concentric radii from sheet to panel to control, with squircle corners.
- Flat: depth by tone and hairline, one small shadow reserved for floating tooltips.
- One family (Hanken Grotesk), tabular numerals for every figure.
- Round device discs with a single Lucide-style stroke icon as the signature figure.
- German UI copy.

## Colors

A near-monochrome graphite-and-silver night palette with a single rationed yellow.

### Primary
- **Signal Yellow** (`signal-yellow`): the one filled primary action per area ("Gerät zuordnen", "Speichern") and the "unknown device" signal everywhere it appears: graph node ring and link, alert panel tint, nav count badge, table row tint, avatar, tag, ranking fill. Also the focus outline and text selection. Hover lightens it to `signal-yellow-hover`. Text on yellow is always `on-light`.

### Neutral
- **Graphite** (`graphite`): the work sheet and every panel on it. Owner-pinned main colour.
- **Silver** (`silver`): primary text, online status dots, the router hub disc, chart bars and active switch track. Owner-pinned main colour.
- **Frame Black** (`frame`): one step darker than Graphite; the shell around the sheet, plus wells set into it (search, inputs, select, segmented control, tooltip, unknown-device disc interior).
- **Raised** (`raised`) and **Raised Two** (`raised-2`): hover rows, icon discs, active segmented option, selected node.
- **Hairline** (`line`) and **Strong Hairline** (`line-strong`): borders, dividers, chart gridlines, graph rings; the strong variant for button outlines and disc borders.
- **Muted Silver** (`text-2`) and **Faint Silver** (`text-3`): secondary text, then labels, timestamps and offline states.
- **Signal Wash** (`signal-soft`) and **Signal Edge** (`signal-line`): translucent yellow fill and border for unknown-device rows, tags and the alert panel (the alert panel mixes 6% yellow into Graphite).

### Named Rules
**The Rationed Yellow Rule.** Yellow appears on exactly one filled primary action per area and on the unknown-device signal. Never on decoration, headings, icons for their own sake, charts of normal data, or a second button in the same area.

**The No Traffic Light Rule.** Status stays inside the palette: online is a filled silver dot, offline is a hollow ring (dashed disc on the graph), unknown is yellow. No green, no red, no amber-for-warning.

**The No Slop Rule.** No purple, violet or indigo; no emojis; no glow; no glass or blur cards; at most one gradient area per page, never on buttons or text (the current build uses none).

## Typography

**Display Font:** Hanken Grotesk (self-hosted latin woff2, weights 400 to 700, with `system-ui, sans-serif`)
**Body Font:** Hanken Grotesk
**Label/Mono Font:** none; figures use tabular numerals of the same family.

**Character:** One sober grotesk carries everything. Hierarchy comes from size and the variable weights 650 (headings and figures), 550 to 600 (names, buttons) and 400 to 500 (text), never from a second family.

### Hierarchy
- **Display** (650, 28px, 1.15, -0.02em, tabular): the four network facts on the overview; drops to 22px under 560px.
- **Headline** (650, 22px, 1.2, -0.015em): the one page title in the top bar.
- **Title** (650, 15 to 16px): panel headings, detail and alert headings, person names.
- **Body** (400, 14px, 1.45): base text. Tables, field labels, sub-lines and lists run at **Body Small** (13px).
- **Label** (500, 12px; 11px for chart axes and the kbd hint): nav group labels, tags, chips, legends, footnotes. Sentence case, no tracking, no uppercase.

### Named Rules
**The One Family Rule.** Hanken Grotesk only. Never add a display or mono face.

**The Tabular Figures Rule.** Every number (counts, bytes, IPs, MACs, times) is set with tabular numerals so columns and live values do not jitter.

## Layout

App shell is a two-column grid: a 232px left rail (logo top left, nav with icon, label and right-aligned count, connection status at the foot) and a fluid sheet inset 12px from the frame edge. The sheet pads 24px and stacks a top bar (title with sub-line, search, sample-data tag) above the page content with a 24px gap; pages stack panels with 16px gaps.

Spacing runs on a 4px-based scale (`s-1` to `s-7`), mostly 8, 12, 16 and 24px. Density is desktop-first and compact: 38px controls, 10px table cell padding, 12px list rows divided by hairlines.

Responsive behaviour: at 1180px the graph detail panel moves below the graph and the facts strip becomes 2x2. At 900px the rail becomes a sticky top bar with a horizontally scrolling icon-and-label nav, the sheet pads 16px and its radius drops to 24px, two-column grids collapse, and wide tables and the segmented filter scroll horizontally with a hint line. At 560px the nav shows icons only (the unknown count stays as a badge) and the graph keeps a 700px minimum width inside a horizontal scroller.

## Elevation & Depth

Flat by default. Depth is tonal: Frame is the lowest layer, Graphite sheet and panels sit on it, Raised tones mark hover and selection, and Frame reappears as a recessed well for inputs. Every surface edge is a 1px hairline.

### Shadow Vocabulary
- **Float** (`box-shadow: 0 1px 2px rgb(0 0 0 / .18), 0 8px 24px -12px rgb(0 0 0 / .35)`): only for the floating chart tooltip.
- **Graph halo** (`box-shadow: 0 0 0 4px <graphite>`; hub `0 0 0 8px <graphite>, 0 0 0 9px <line>`): solid rings in the sheet colour that cut link lines away from node discs. A knockout, not a glow.

### Named Rules
**The Tone Not Shadow Rule.** Surfaces separate by graphite steps and hairlines. A shadow is allowed only on something that floats above content (tooltip).

## Shapes

**The Concentric Corner Rule.** Nested corners are concentric: inner radius = outer radius − border − padding, but never below half of the outer radius. In CSS this is `max(calc(outer - border - padding), calc(outer / 2))`, chained sheet → panel → control. With squircle support the sheet is 40px, so panels compute to 20px and controls to 10px; without it the sheet is 32px, giving 16px and 8px. Under 900px the sheet is 24px (panel 12px, control 6px). A container that wraps controls computes outward the same way (segmented control: control radius + border + 3px inset). In Blazor or any other stack, derive inner radii from the parent with this formula instead of hard-coding them.

**The Squircle Rule.** Rounded surfaces and controls (sheet, panel, rail status card, nav item, button, search, kbd, segmented control and its options, select, input, tooltip) get `corner-shape: squircle` inside `@supports (corner-shape: squircle)`, with `border-radius` as the fallback. Circles and pills (device discs, avatars, dots, tags, chips, switches, rank tracks) stay plain round and never get squircle.

Everything that represents a device or a person is a circle. Small one-off radii exist only on tiny inline pieces (chart bar tops 4px, node name labels 6px).

## Components

### Buttons
Firm and plain: outlined by default, one yellow fill per area.
- **Shape:** control radius (10px, 8px fallback), 38px tall, single line, weight 600, optional 18px stroke icon left.
- **Primary:** Signal Yellow fill and border, `on-light` text, 16px side padding. Hover `signal-yellow-hover`. Label is verb plus object ("Gerät zuordnen").
- **Secondary:** transparent with a `line-strong` border and Silver text; hover fills `raised`.
- **Quiet:** borderless, `text-2`, 12px side padding (e.g. "Bewegung starten", panel-header links).
- **Icon:** 38px square variant of secondary.
- **States:** press nudges 1px down; focus is a 2px yellow outline with 2px offset; hover effects only under `(hover: hover)`; 120ms colour transitions.

### Chips and Tags
- **Tag:** 24px pill, 1px hairline, 12px `text-2`, optional leading dot. Unknown variant uses Signal Wash fill, Signal Edge border, yellow text. Used for status and the "Beispieldaten" label.
- **Chip:** 30px pill with a 14px icon and a 6px status dot; lists a person's devices.

### Cards / Containers
- **Sheet:** Graphite, 1px hairline, sheet radius, 24px padding; the single inset work surface.
- **Panel:** Graphite on Graphite, separated only by its 1px hairline; panel radius; 16px padding. Header is a 15px title with a muted sub-line and optional quiet action.
- **Alert panel:** a panel with Signal Edge border and a 6% yellow mix, holding a mini orbit illustration, the facts of the unknown device and its actions.
- **Facts strip:** one panel split into four cells by vertical hairlines, Display figures with label and note.

### Inputs / Fields
- **Style:** 38px, Frame well, 1px hairline, control radius, 12px padding, Silver text, `text-3` placeholder. Labels sit above at 13px `text-2`.
- **Search:** same well, 300px, leading search icon and a `/` kbd hint; border strengthens to `line-strong` on focus-within.
- **Focus:** 2px yellow outline.
- **Segmented control:** Frame well with 3px inset; active option `raised-2` with Silver text.
- **Switch:** 40x22 pill; off `line-strong` track with Silver knob, on Silver track with Frame knob. No colour beyond the palette.

### Navigation
- **Rail item:** 38px row, 18px stroke icon, 14px label in `text-2`, count right-aligned at 12px `text-3`. Hover `raised`. Active item takes the Graphite sheet colour with a hairline border, so it reads as a piece of the sheet. The unknown-device count is a yellow pill badge.
- **Mobile:** rail turns into a sticky top bar; under 560px icons only.

### Device Disc (signature)
A circle holding one stroke icon: 52px on the graph, 44px in the detail head, 36px in alerts, 30 to 32px in tables and rankings. Online: `raised` fill with `line-strong` border. Offline: Graphite fill, dashed border, `text-3` icon. Unknown: Frame fill with a 1.5px yellow ring and yellow icon. Selected: Silver border on `raised-2`. The router hub is a 76px solid Silver disc with a dark icon.

### Orbit Graph (signature)
Router at the centre, three hairline rings labelled LAN, WLAN 5 GHz and WLAN 2,4 GHz, each device placed on its ring with a name label and today's volume below. Links are Silver, their stroke width follows current throughput (1 to 4px); offline links are thin and dashed, the unknown device's link is yellow. Nodes drift slowly along their ring (sine drift, off under reduced motion and behind a "Bewegung starten/anhalten" toggle); the unknown node pulses outward twice in yellow when the graph opens, then stays still. Person filter as a segmented control, a legend and a footnote explaining line weight. A 320px detail panel beside it identifies the selected device and carries the yellow "Gerät zuordnen" action.

### Data Display
- **Column chart:** Silver bars at 78% opacity with 4px top corners, current hour at 38%, hairline gridlines, 11px axis labels; hover raises a bar to full opacity and shows the floating tooltip.
- **Ranking:** icon disc, name, value and a 6px pill track filled Silver (yellow for the unknown device).
- **Table:** 13px, hairline row dividers, sortable headers with a chevron, hover row `raised`, unknown row Signal Wash.

## Do's and Don'ts

### Do:
- **Do** build every screen from Graphite (#2B2D31) and Silver (#D9DADC), with Frame one step darker around the sheet.
- **Do** keep Yellow (#FFC93C) to the single filled primary action per area and the unknown-device signal.
- **Do** show status as silver dot (online), hollow ring (offline), yellow (unknown).
- **Do** compute nested radii with `max(outer − border − padding, outer / 2)`: 40 → 20 → 10px with squircle, 32 → 16 → 8px without.
- **Do** put `corner-shape: squircle` on rounded surfaces and controls behind `@supports`, with `border-radius` as fallback.
- **Do** separate surfaces with tone and 1px hairlines; reserve the float shadow for tooltips.
- **Do** draw devices and people as circles with one stroke icon from one icon family (Lucide, 1.75 stroke).
- **Do** set every number in tabular figures and name its source and time range.
- **Do** honour reduced motion: drift, pulse and transitions switch off.

### Don't:
- **Don't** use green, red or any traffic-light colour for status.
- **Don't** use purple, violet or indigo, or any accent outside the palette.
- **Don't** use emojis, glow, glass or blur cards, or gradients on buttons or text.
- **Don't** put a second yellow button in the same area or use yellow as decoration.
- **Don't** hard-code an inner radius that ignores the concentric rule, and don't go below half the outer radius.
- **Don't** apply squircle to circles or pills.
- **Don't** add a second font family or uppercase tracked labels.
- **Don't** fall back to the grey admin table with a blue accent and a donut chart.
