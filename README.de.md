# HomeNet Panel

[English](README.md) | **Deutsch**

Ein selbst gehostetes Dashboard fürs Heimnetz, gebaut mit C# und .NET. Es zeigt, welche Geräte online sind und wie viele Daten jedes Gerät verbraucht, warnt vor unbekannten Geräten und ordnet Geräte Personen zu.

> **Stand:** Planung. Die Architektur wird gerade entworfen. Noch kein Anwendungscode.

## Ziele

- **Geräte erkennen:** jedes Gerät im lokalen Netz finden und festhalten, wann es zu sehen war.
- **Verbrauch je Gerät:** Download und Upload je Gerät im zeitlichen Verlauf.
- **Warnungen:** melden, wenn ein unbekanntes Gerät ins Netz kommt oder sich auffällig verhält.
- **Personen:** Geräte Personen zuordnen und das Dashboard danach filtern.

## Technik

| Teil | Technik |
|---|---|
| Backend | C#, .NET 10 |
| Datenbank | PostgreSQL 18 |
| Lokale Infrastruktur | Podman oder Docker (Compose) |

## Datenquellen

- **Netzwerk-Scan:** ARP, Ping und mDNS im lokalen Subnetz. Funktioniert mit jedem Router.
- **Router-API:** Starlink-Router bieten lokal eine gRPC-Schnittstelle mit verbundenen Geräten, Signalstärke und Byte-Zählern je Gerät. Andere Router lassen sich später als eigene Datenquelle ergänzen.

## Lokal starten

Voraussetzungen: [.NET SDK 10](https://dotnet.microsoft.com/download) und Podman oder Docker mit Compose.

```bash
# 1. Lokale Konfiguration anlegen (wird nie committet)
cp .env.example .env
# danach in .env ein eigenes POSTGRES_PASSWORD setzen

# 2. Datenbank starten
podman compose up -d      # oder: docker compose up -d
```

Die Datenbank lauscht nur auf `127.0.0.1` und ist damit von anderen Geräten im Netz nicht erreichbar.

## Aufbau

```
homenet-panel/
├── docs/            Architektur- und Designzeichnungen
├── compose.yaml     lokale PostgreSQL-Datenbank
├── .env.example     Vorlage für die Konfiguration
└── global.json      festgelegte .NET-SDK-Version
```

Die .NET-Solution folgt, sobald die Architektur steht.

## Datenschutz

Alle Daten bleiben auf dem eigenen Rechner. Das Panel schickt nichts an fremde Dienste.

## Lizenz

[MIT](LICENSE)
