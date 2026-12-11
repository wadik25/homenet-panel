using System.Net;
using HomeNet.Domain.Devices;
using HomeNet.Domain.Usage;

namespace HomeNet.Domain.Observations;

/// <summary>Everything all sources reported about one device (one full MAC address) in one run.</summary>
public sealed record DeviceSighting(MacAddress Mac)
{
    public IPAddress? IpAddress { get; init; }

    public string? Name { get; init; }

    public ConnectionType Connection { get; init; }

    public int? SignalDbm { get; init; }

    public ByteCounters? Counters { get; init; }

    public bool IsPresent { get; init; }
}
