# HomeNet Panel

**English** | [Deutsch](README.de.md)

A self-hosted dashboard for the home network, built with C# and .NET. It shows which devices are online and how much data each one uses, warns about unknown devices and lets you group devices by person.

> **Status:** Devices are discovered, enriched with router data and stored in PostgreSQL. A Blazor interface shows the network live and lets you name devices, group them by person and handle alerts. Next: the network graph page from the [design mockup](docs/design/mockup/index.html).

## Goals

- **Device discovery:** find every device on the local network and keep a history of when it was seen.
- **Usage per device:** download and upload per device, over time.
- **Alerts:** notify when an unknown device joins the network or behaves unusually.
- **People:** assign devices to people and filter the dashboard by them.

## Tech stack

| Part | Technology |
|---|---|
| Backend | C#, .NET 10, ASP.NET Core Minimal API |
| Database | PostgreSQL 18, Entity Framework Core 10 (Npgsql) |
| Router access | gRPC (Grpc.Net.Client) |
| Tests | xUnit v3 |
| Frontend | Blazor (Interactive Server), plain CSS from the project's own design system |
| Local infrastructure | Podman or Docker (Compose) |

## How it works

Every 60 seconds a background worker collects observations from all data sources, merges them per device and updates the database.

```
NetworkScanner ─┐
                ├─► ObservationMerger ─► DeviceTracker ─► PostgreSQL ─► /api/...
StarlinkRouter ─┘     (one sighting         (new device → alert,
                       per MAC)              usage per hour)
```

### Data sources

- **Network scan (any router):** sends one small UDP packet to every address in the subnet. The kernel then has to resolve each address via ARP, and the answers land in the neighbour table (`ip neigh`). The scanner reads that table twice. Only entries in state `REACHABLE` count as "present"; older entries (`STALE`) are used only to match IP and MAC. No root rights are needed.
- **Starlink router (optional):** the router has a local gRPC API (`192.168.1.1:9000`) with the connected clients, Wi-Fi band, signal strength and byte counters per device. The project contains its own minimal `.proto` with only the fields it uses.

### Findings about the Starlink API

- **Masked MAC addresses:** the router only returns the first half of each client MAC (`aa:bb:cc:XX:XX:XX`). The merger therefore matches router entries to scan results by IP address plus MAC prefix and discards entries that cannot be matched unambiguously.
- **Counter direction:** `rx_stats` is what the client *downloads*, `tx_stats` what it uploads. Verified with a 30 MB test download.
- **Counters lag and reset:** the values are 20–40 seconds behind and start at zero on every reconnect. Usage is therefore the difference between two readings, and a smaller value counts as a reset.

### Interface

Blazor Server renders the pages on the server and keeps the browser up to date over one SignalR connection. After every collector run the open pages reload by themselves, without polling.

- **Übersicht (overview):** devices online, unknown devices, usage today per hour, top consumers, the newest unknown device with its actions.
- **Geräte (devices):** sortable table with status filter and search (`/` jumps to the search field).
- **Personen (people):** create, rename and delete people; devices without a person.
- **Warnungen (alerts):** open alerts, identify or dismiss.

Identifying a device (name and optionally a person) marks it as known and closes its alert. The design follows [DESIGN.md](DESIGN.md): graphite and silver, yellow only for the main action and for unknown devices.

### Domain rules

- A device is identified by its MAC address. Phones often use a private (randomised) MAC per network; the panel flags these.
- A device is **online** if it was seen in the last 5 minutes.
- A new MAC creates an open **alert** until the device is identified (name and optionally a person).
- The router itself (the configured `STARLINK_ROUTER_ADDRESS`) is known from the start as "Starlink-Router" and never raises an alert.
- Usage is stored in hourly buckets (UTC) per device.

## API

| Endpoint | Returns |
|---|---|
| `GET /api/devices` | all devices with status, connection, signal and today's usage |
| `GET /api/usage/today` | total usage today, per hour |
| `POST /api/devices/{id}/identify` | name a device and assign a person: `{ "name": "...", "personId": null }` |
| `GET /api/alerts` | open alerts |
| `POST /api/alerts/{id}/resolve` | close an alert without identifying the device |
| `GET /api/people` | people with device count and today's usage |
| `POST /api/people`, `PUT /api/people/{id}`, `DELETE /api/people/{id}` | create, rename, delete a person (devices stay, without owner) |

## Getting started

Requirements: [.NET SDK 10](https://dotnet.microsoft.com/download) and Podman or Docker with Compose. Network scanning uses `ip neigh`, so it runs on Linux.

```bash
# 1. Create your local configuration (never committed)
cp .env.example .env
# then set your own POSTGRES_PASSWORD and your SCAN_SUBNET in .env

# 2. Start the database
podman compose up -d      # or: docker compose up -d

# 3. Create the tables
dotnet tool restore
dotnet ef database update -p src/HomeNet.Infrastructure -s src/HomeNet.Web

# 4. Start the panel (http://localhost:5100)
dotnet run --project src/HomeNet.Web

# Tests
dotnet test
```

The database only listens on `127.0.0.1`, so it is not reachable from other devices on the network. Without a Starlink router, set `STARLINK_ROUTER_ADDRESS=` (empty) in `.env`.

## Project structure

```
homenet-panel/
├── src/
│   ├── HomeNet.Domain/          entities and rules, no dependencies
│   ├── HomeNet.Infrastructure/  database, network scanner, Starlink client, background worker, panel queries and commands
│   └── HomeNet.Web/             ASP.NET Core host: Blazor pages, API endpoints, CSS
├── tests/HomeNet.Tests/         unit tests
├── docs/design/                 design mockup and sketches
├── compose.yaml                 local PostgreSQL
├── .env.example                 configuration template
└── global.json                  pinned .NET SDK version
```

## Privacy

All data stays on your own machine. The panel does not send anything to external services.

## License

[MIT](LICENSE)
