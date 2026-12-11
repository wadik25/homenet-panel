# HomeNet Panel

[English](README.md) | **Deutsch**

Ein selbst gehostetes Dashboard fürs Heimnetz, gebaut mit C# und .NET. Es zeigt, welche Geräte online sind und wie viele Daten jedes Gerät verbraucht, warnt vor unbekannten Geräten und ordnet Geräte Personen zu.

> **Stand:** Geräte werden erkannt, mit Router-Daten ergänzt und in PostgreSQL gespeichert. Eine Blazor-Oberfläche zeigt das Netz live; Geräte lassen sich benennen, Personen zuordnen und Warnungen bearbeiten. Als Nächstes: die Netzwerk-Graph-Seite aus dem [Design-Entwurf](docs/design/mockup/index.html).

## Ziele

- **Geräte erkennen:** jedes Gerät im lokalen Netz finden und festhalten, wann es zu sehen war.
- **Verbrauch je Gerät:** Download und Upload je Gerät im zeitlichen Verlauf.
- **Warnungen:** melden, wenn ein unbekanntes Gerät ins Netz kommt oder sich auffällig verhält.
- **Personen:** Geräte Personen zuordnen und das Dashboard danach filtern.

## Technik

| Teil | Technik |
|---|---|
| Backend | C#, .NET 10, ASP.NET Core Minimal API |
| Datenbank | PostgreSQL 18, Entity Framework Core 10 (Npgsql) |
| Router-Zugriff | gRPC (Grpc.Net.Client) |
| Tests | xUnit v3 |
| Frontend | Blazor (Interactive Server), eigenes CSS nach dem Designsystem des Projekts |
| Lokale Infrastruktur | Podman oder Docker (Compose) |

## Funktionsweise

Alle 60 Sekunden sammelt ein Hintergrunddienst Beobachtungen aus allen Datenquellen, führt sie je Gerät zusammen und aktualisiert die Datenbank.

```
NetworkScanner ─┐
                ├─► ObservationMerger ─► DeviceTracker ─► PostgreSQL ─► /api/...
StarlinkRouter ─┘     (ein Fund              (neues Gerät → Warnung,
                       je MAC)                Verbrauch je Stunde)
```

### Datenquellen

- **Netzwerk-Scan (jeder Router):** schickt an jede Adresse im Subnetz ein kleines UDP-Paket. Dadurch muss der Kernel jede Adresse per ARP auflösen, und die Antworten landen in der Nachbartabelle (`ip neigh`). Der Scanner liest diese Tabelle zweimal. Nur Einträge im Zustand `REACHABLE` gelten als „da“; ältere Einträge (`STALE`) dienen nur zur Zuordnung von IP und MAC. Root-Rechte sind nicht nötig.
- **Starlink-Router (optional):** Der Router hat lokal eine gRPC-Schnittstelle (`192.168.1.1:9000`) mit den verbundenen Geräten, WLAN-Band, Signalstärke und Byte-Zählern je Gerät. Das Projekt enthält eine eigene, minimale `.proto` mit nur den genutzten Feldern.

### Erkenntnisse zur Starlink-API

- **Maskierte MAC-Adressen:** Der Router gibt von jeder Geräte-MAC nur die erste Hälfte heraus (`aa:bb:cc:XX:XX:XX`). Die Zusammenführung ordnet Router-Einträge deshalb über IP-Adresse plus MAC-Anfang den Scan-Ergebnissen zu und verwirft Einträge, die nicht eindeutig passen.
- **Zählrichtung:** `rx_stats` ist der *Download* des Geräts, `tx_stats` der Upload. Geprüft mit einem Test-Download von 30 MB.
- **Zähler hängen nach und springen zurück:** Die Werte laufen 20–40 Sekunden hinterher und beginnen bei jeder neuen Verbindung bei null. Verbrauch ist deshalb die Differenz zweier Messungen, und ein kleinerer Wert zählt als Neustart.

### Oberfläche

Blazor Server rendert die Seiten auf dem Server und hält den Browser über eine SignalR-Verbindung aktuell. Nach jedem Lauf des Hintergrunddiensts laden offene Seiten von selbst neu, ohne Abfrage im Sekundentakt.

- **Übersicht:** Geräte online, unbekannte Geräte, Verbrauch heute je Stunde, größte Verbraucher, das neueste unbekannte Gerät mit seinen Aktionen.
- **Geräte:** sortierbare Tabelle mit Statusfilter und Suche (`/` springt ins Suchfeld).
- **Personen:** Personen anlegen, umbenennen, löschen; Geräte ohne Person.
- **Warnungen:** offene Warnungen zuordnen oder schließen.

Ein Gerät zuordnen (Name und optional eine Person) markiert es als bekannt und schließt seine Warnung. Das Design folgt [DESIGN.md](DESIGN.md): Graphit und Silber, Gelb nur für die Hauptaktion und unbekannte Geräte.

### Fachregeln

- Ein Gerät wird über seine MAC-Adresse erkannt. Handys nutzen oft je Netz eine private (zufällige) MAC; das Panel markiert solche Geräte.
- Ein Gerät ist **online**, wenn es in den letzten 5 Minuten gesehen wurde.
- Eine neue MAC erzeugt eine offene **Warnung**, bis das Gerät benannt ist (Name und optional eine Person).
- Der Router selbst (die eingestellte `STARLINK_ROUTER_ADDRESS`) gilt von Anfang an als bekannt („Starlink-Router“) und löst keine Warnung aus.
- Der Verbrauch wird je Gerät in Stundenblöcken (UTC) gespeichert.

## API

| Endpunkt | Liefert |
|---|---|
| `GET /api/devices` | alle Geräte mit Status, Verbindung, Signal und Verbrauch von heute |
| `GET /api/usage/today` | Gesamtverbrauch heute, je Stunde |
| `POST /api/devices/{id}/identify` | Gerät benennen und Person zuordnen: `{ "name": "...", "personId": null }` |
| `GET /api/alerts` | offene Warnungen |
| `POST /api/alerts/{id}/resolve` | Warnung schließen, ohne das Gerät zuzuordnen |
| `GET /api/people` | Personen mit Geräteanzahl und Verbrauch von heute |
| `POST /api/people`, `PUT /api/people/{id}`, `DELETE /api/people/{id}` | Person anlegen, umbenennen, löschen (Geräte bleiben, ohne Besitzer) |

## Lokal starten

Voraussetzungen: [.NET SDK 10](https://dotnet.microsoft.com/download) und Podman oder Docker mit Compose. Der Netzwerk-Scan nutzt `ip neigh` und läuft daher unter Linux.

```bash
# 1. Lokale Konfiguration anlegen (wird nie committet)
cp .env.example .env
# danach in .env ein eigenes POSTGRES_PASSWORD und das eigene SCAN_SUBNET setzen

# 2. Datenbank starten
podman compose up -d      # oder: docker compose up -d

# 3. Tabellen anlegen
dotnet tool restore
dotnet ef database update -p src/HomeNet.Infrastructure -s src/HomeNet.Web

# 4. Panel starten (http://localhost:5100)
dotnet run --project src/HomeNet.Web

# Tests
dotnet test
```

Die Datenbank lauscht nur auf `127.0.0.1` und ist damit von anderen Geräten im Netz nicht erreichbar. Ohne Starlink-Router in `.env` `STARLINK_ROUTER_ADDRESS=` (leer) setzen.

## Aufbau

```
homenet-panel/
├── src/
│   ├── HomeNet.Domain/          Entitäten und Regeln, ohne Abhängigkeiten
│   ├── HomeNet.Infrastructure/  Datenbank, Netzwerk-Scanner, Starlink-Client, Hintergrunddienst, Abfragen und Aktionen fürs Panel
│   └── HomeNet.Web/             ASP.NET-Core-Host: Blazor-Seiten, API-Endpunkte, CSS
├── tests/HomeNet.Tests/         Unit-Tests
├── docs/design/                 Design-Entwurf und Skizzen
├── compose.yaml                 lokale PostgreSQL-Datenbank
├── .env.example                 Vorlage für die Konfiguration
└── global.json                  festgelegte .NET-SDK-Version
```

## Datenschutz

Alle Daten bleiben auf dem eigenen Rechner. Das Panel schickt nichts an fremde Dienste.

## Lizenz

[MIT](LICENSE)
