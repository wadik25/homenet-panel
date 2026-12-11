using HomeNet.Domain.Devices;

namespace HomeNet.Domain.Observations;

/// <summary>Combines what all sources saw into one sighting per MAC address.</summary>
public static class ObservationMerger
{
    public static IReadOnlyList<DeviceSighting> Merge(IEnumerable<NetworkObservation> observations)
    {
        ArgumentNullException.ThrowIfNull(observations);
        var all = observations.ToList();

        // Observations with a full MAC and an IP tell us which MAC currently sits behind which IP.
        var withFullMac = all.Where(o => o.Mac is not null && o.IpAddress is not null).ToList();

        var resolved = new List<(MacAddress Mac, NetworkObservation Observation)>();
        foreach (var observation in all)
        {
            if (observation.Mac is { } mac)
            {
                resolved.Add((mac, observation));
                continue;
            }

            // A masked MAC is resolved through its IP, and the visible prefix has to match as well.
            var candidates = withFullMac
                .Where(o => o.IpAddress!.Equals(observation.IpAddress) && StartsWith(o.Mac!.Value, observation.MacPrefix))
                .Select(o => o.Mac!.Value)
                .Distinct()
                .ToList();

            if (candidates.Count == 1)
            {
                resolved.Add((candidates[0], observation));
            }
        }

        return resolved
            .GroupBy(r => r.Mac, r => r.Observation)
            .Select(group => Combine(group.Key, group.ToList()))
            .ToList();
    }

    private static bool StartsWith(MacAddress mac, string? prefix) =>
        string.IsNullOrEmpty(prefix) || mac.ToString().StartsWith(prefix, StringComparison.OrdinalIgnoreCase);

    private static DeviceSighting Combine(MacAddress mac, List<NetworkObservation> all)
    {
        var scan = all.Where(o => o.Source == ObservationSource.NetworkScan);
        var other = all.Where(o => o.Source != ObservationSource.NetworkScan);

        return new DeviceSighting(mac)
        {
            // The neighbour table is the current truth for IPs; router leases can be outdated.
            IpAddress = scan.Concat(other).Select(o => o.IpAddress).FirstOrDefault(ip => ip is not null),
            Name = all.Select(o => o.Name).FirstOrDefault(n => !string.IsNullOrWhiteSpace(n)),
            Connection = all.Select(o => o.Connection).FirstOrDefault(c => c != ConnectionType.Unknown),
            SignalDbm = all.Select(o => o.SignalDbm).FirstOrDefault(s => s is not null),
            Counters = all.Select(o => o.Counters).FirstOrDefault(c => c is not null),
            IsPresent = all.Any(o => o.IsPresent),
        };
    }
}
