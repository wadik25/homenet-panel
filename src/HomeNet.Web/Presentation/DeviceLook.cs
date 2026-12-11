using HomeNet.Domain.Devices;
using HomeNet.Infrastructure.Panel;

namespace HomeNet.Web.Presentation;

/// <summary>
/// How a device appears: icon and connection label. The type is a guess from the reported
/// name, because the network does not tell what a device is.
/// </summary>
public static class DeviceLook
{
    // Order matters: "Galaxy-Tab" is a tablet before "Galaxy" makes it a phone.
    private static readonly (string Icon, string[] Hints)[] Kinds =
    [
        ("router", ["router", "starlink", "fritz", "gateway"]),
        ("tablet-smartphone", ["tab", "ipad", "tablet"]),
        ("smartphone", ["iphone", "android", "galaxy", "pixel", "phone", "redmi", "xiaomi", "oneplus"]),
        ("laptop", ["laptop", "notebook", "thinkpad", "macbook", "book"]),
        ("printer", ["printer", "drucker", "epson", "canon", "brother", "hp"]),
        ("lightbulb", ["l530", "l510", "tapo", "bulb", "lamp", "licht", "hue", "wiz"]),
        ("tv", ["tv", "fernseher", "bravia", "webos"]),
        ("cast", ["chromecast", "cast", "firetv", "fire-tv", "roku"]),
        ("speaker", ["echo", "speaker", "sonos", "lautsprecher", "homepod", "nest-audio"]),
        ("gamepad-2", ["ps4", "ps5", "playstation", "xbox", "nintendo", "switch"]),
        ("monitor", ["pc", "desktop", "imac", "workstation"]),
    ];

    public static string Icon(DeviceRow device, string? routerIp)
    {
        ArgumentNullException.ThrowIfNull(device);
        if (routerIp is not null && device.IpAddress == routerIp)
        {
            return "router";
        }

        if (string.Equals(device.ReportedName, Environment.MachineName, StringComparison.OrdinalIgnoreCase))
        {
            return "monitor";
        }

        return Guess($"{device.Name} {device.ReportedName}");
    }

    public static string Guess(string name)
    {
        var text = name.ToUpperInvariant();
        foreach (var (icon, hints) in Kinds)
        {
            if (hints.Any(h => text.Contains(h.ToUpperInvariant(), StringComparison.Ordinal)))
            {
                return icon;
            }
        }

        return "circle-help";
    }

    public static string Connection(ConnectionType connection) => connection switch
    {
        ConnectionType.Ethernet => "LAN",
        ConnectionType.Wifi5GHz => "WLAN 5 GHz",
        ConnectionType.Wifi24GHz => "WLAN 2,4 GHz",
        _ => "unbekannt",
    };

    /// <summary>Short label for tight spaces ("5 GHz").</summary>
    public static string ConnectionShort(ConnectionType connection) => connection switch
    {
        ConnectionType.Ethernet => "LAN",
        ConnectionType.Wifi5GHz => "5 GHz",
        ConnectionType.Wifi24GHz => "2,4 GHz",
        _ => "–",
    };

    /// <summary>"im WLAN", "im LAN" or "im Netz", for sentences.</summary>
    public static string Where(ConnectionType connection) => connection switch
    {
        ConnectionType.Ethernet => "im LAN",
        ConnectionType.Wifi5GHz or ConnectionType.Wifi24GHz => "im WLAN",
        _ => "im Netz",
    };

    /// <summary>Signal level 1–4 for the bar glyph.</summary>
    public static int SignalLevel(int dbm) => dbm > -55 ? 4 : dbm > -62 ? 3 : dbm > -68 ? 2 : 1;
}
