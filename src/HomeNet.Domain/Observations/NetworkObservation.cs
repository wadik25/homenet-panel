using System.Net;
using HomeNet.Domain.Devices;
using HomeNet.Domain.Usage;

namespace HomeNet.Domain.Observations;

public enum ObservationSource
{
    NetworkScan = 1,
    Router = 2,
}

/// <summary>What one data source saw about one device in one collection run.</summary>
/// <param name="Mac">
/// The full MAC address, when the source knows it. The Starlink router masks the last three bytes
/// ("aa:bb:cc:XX:XX:XX"); its observations only carry <see cref="MacPrefix"/> and an IP address.
/// </param>
public sealed record NetworkObservation(MacAddress? Mac, ObservationSource Source)
{
    /// <summary>The visible start of a masked MAC address, e.g. "aa:bb:cc".</summary>
    public string? MacPrefix { get; init; }

    public IPAddress? IpAddress { get; init; }

    public string? Name { get; init; }

    public ConnectionType Connection { get; init; }

    public int? SignalDbm { get; init; }

    public ByteCounters? Counters { get; init; }

    /// <summary>True when the source has evidence the device is on the network right now.</summary>
    public bool IsPresent { get; init; }
}
