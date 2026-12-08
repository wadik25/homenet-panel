---
version: 1
slug: "docs-design-mockup-index-html"
primary_target: "docs/design/mockup/index.html"
related_targets: []
---

## Scope

Design mockup of the HomeNet Panel app shell: Overview, Network graph, Devices table, People, Alerts. Mode: Operate. Static HTML/CSS/JS, German UI, desktop first (owner only uses the PC), must not break on mobile.

## Direction contract

THESIS: The home network as a small solar system: the router is the hub, every device orbits it on the ring of its connection (LAN, 5 GHz, 2.4 GHz). Refuses the category default of a grey admin table with a blue accent and a donut chart.

OWN-WORLD: Graphite ground (#2B2D31 family, one step darker for the frame) with Silver (#D9DADC) text and hairlines; Yellow (#FFC93C) only on the one primary action per area and on the "unknown device" signal. Inset work sheet inside a darker frame, every nested corner concentric (outer − border − padding, floor half) with corner-shape: squircle. Round device nodes with one Lucide stroke icon each. Tabular numerals, Hanken Grotesk, no second family.

STORY: Owner opens the panel, sees at once how many devices are online and that one is unknown, opens it, assigns it to a person or blocks it.

FIRST VIEWPORT: Left rail (logo top left, nav with icon and label, counts right). Sheet: title row with live status; one strip of four network facts; the unknown-device panel with the yellow "Gerät zuordnen" action; usage chart of the last 24 h; top consumers list.

FORM: pinned by the owner. seed: none (pinned) "Ich möchte für eine Seite haben, wo man so ein Graph hat, wo man die Sachen schweben sieht ... Kreise mit einem Icon ... links Übersichtsseiten ... Silber-Schwarz-Kombinationen ... ganz oben links dann irgendein Logo". Signature move: the orbit graph, nodes drift slowly on their rings, line weight follows live throughput, the unknown device pulses once in yellow.

FINISH: unreviewed and undocumented is unfinished; this build ends with the finish review, the verdict, DESIGN.md, and every shipping raster carrying its provenance
