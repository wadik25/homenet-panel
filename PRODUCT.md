# Product

<!-- impeccable:product-schema 1 -->

## Platform

web

## Stack

Backend C# / .NET 10, PostgreSQL 18. Frontend later in Blazor (decided 2026-12-08), so the whole project stays in C#. Design mockups are static HTML/CSS/JS under `docs/design/`.

## Users

One person: the owner of the home network (Maxim), at his desktop PC at home. He administers the network; other household members only appear as owners of devices, not as users of the panel.

Secondary audience: recruiters and developers reading the GitHub repository, who judge the project's planning and C# craft.

## Product Purpose

Show what is happening in the home network: which devices are online, how much data each one uses, and warn immediately when an unknown device joins. Success: a new device is noticed within minutes and can be identified, assigned to a person or blocked.

## Positioning

Runs entirely on the owner's own PC and combines two data sources: its own network scan (ARP, ping, mDNS) for presence, and the Starlink router's local gRPC API for names, signal and byte counters per device.

## Operating Context

- Heimnetz behind a Starlink router (192.168.1.1, local gRPC API on port 9000, no authentication, unofficial).
- Devices on LAN, 5 GHz and 2.4 GHz Wi-Fi. Phones often use private (randomized) MAC addresses.
- The panel is opened on demand and left open in a browser tab on the desktop.

## Capabilities and Constraints

- First features: device discovery and usage per device. Later: alerts, grouping by person, device details.
- Router byte counters reset on every reconnect; usage is computed from stored snapshots.
- LAN devices only partly report usage through the router. `upload_mb` from the router is unreliable.
- UI language: German.
- No external services; all data stays local. Public repo later, so no secrets and no real MAC addresses in committed data.

## Brand Commitments

- Name: HomeNet Panel. Logo still to be designed.
- Palette pinned by the owner: Gray `#2B2D31` and Silver `#D9DADC` as main colours, Yellow `#FFC93C` only for primary actions and a few signals.
- Nested radii are concentric: inner radius = outer radius − border − padding, never below half the outer radius. Corners use `corner-shape: squircle` where supported.
- Clean, professional, no AI-template look: no purple, no emojis, no glow, no glass cards, no gradient buttons.

## Evidence on Hand

- `docs/design/skizze-netzwerkgraph.png`: owner's sketch of the graph page (sidebar with logo and three nav items, router in the centre, devices floating around it).
- No real usage statistics or screenshots yet. Mockup data is synthetic and must be labelled as such.

## Product Principles

1. Unknown devices are the most important signal on every screen.
2. Every number names its source and time range.
3. The owner can identify a device in a few clicks: name, person, type.
4. Local first: nothing leaves the PC.
