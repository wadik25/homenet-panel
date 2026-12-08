# HomeNet Panel

**English** | [Deutsch](README.de.md)

A self-hosted dashboard for the home network, built with C# and .NET. It shows which devices are online and how much data each one uses, warns about unknown devices and lets you group devices by person.

> **Status:** Planning. The architecture is being designed. No application code yet.

## Goals

- **Device discovery:** find every device on the local network and keep a history of when it was seen.
- **Usage per device:** download and upload per device, over time.
- **Alerts:** notify when an unknown device joins the network or behaves unusually.
- **People:** assign devices to people and filter the dashboard by them.

## Tech stack

| Part | Technology |
|---|---|
| Backend | C#, .NET 10 |
| Database | PostgreSQL 18 |
| Local infrastructure | Podman or Docker (Compose) |

## Data sources

- **Network scan:** ARP, ping and mDNS on the local subnet. Works with any router.
- **Router API:** Starlink routers expose a local gRPC API with connected clients, signal strength and byte counters per device. Other routers can be added as separate data sources later.

## Getting started

Requirements: [.NET SDK 10](https://dotnet.microsoft.com/download) and Podman or Docker with Compose.

```bash
# 1. Create your local configuration (never committed)
cp .env.example .env
# then set your own POSTGRES_PASSWORD in .env

# 2. Start the database
podman compose up -d      # or: docker compose up -d
```

The database only listens on `127.0.0.1`, so it is not reachable from other devices on the network.

## Project structure

```
homenet-panel/
├── docs/            architecture and design drawings
├── compose.yaml     local PostgreSQL
├── .env.example     configuration template
└── global.json      pinned .NET SDK version
```

The .NET solution follows once the architecture is final.

## Privacy

All data stays on your own machine. The panel does not send anything to external services.

## License

[MIT](LICENSE)
