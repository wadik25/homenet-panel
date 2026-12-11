using System.Net;
using System.Text.Json;
using HomeNet.Domain.Devices;

namespace HomeNet.Infrastructure.Scanning;

public sealed record NeighborEntry(IPAddress IpAddress, MacAddress Mac, string Interface, string State)
{
    /// <summary>Only REACHABLE means the device answered recently. STALE entries can stay for hours.</summary>
    public bool IsReachable => State is "REACHABLE" or "PERMANENT";
}

/// <summary>Parses the Linux neighbour table as printed by <c>ip -4 -j neigh show</c>.</summary>
public static class NeighborTable
{
    public static IReadOnlyList<NeighborEntry> ParseJson(string json)
    {
        using var document = JsonDocument.Parse(string.IsNullOrWhiteSpace(json) ? "[]" : json);
        var entries = new List<NeighborEntry>();

        foreach (var item in document.RootElement.EnumerateArray())
        {
            if (!item.TryGetProperty("dst", out var dst) || !IPAddress.TryParse(dst.GetString(), out var ip))
            {
                continue;
            }

            if (!item.TryGetProperty("lladdr", out var lladdr) || !MacAddress.TryParse(lladdr.GetString(), out var mac))
            {
                continue;
            }

            var device = item.TryGetProperty("dev", out var dev) ? dev.GetString() ?? string.Empty : string.Empty;
            var state = item.TryGetProperty("state", out var states) && states.ValueKind == JsonValueKind.Array && states.GetArrayLength() > 0
                ? states[0].GetString() ?? string.Empty
                : string.Empty;

            // FAILED/INCOMPLETE entries can still carry an old address; it is no longer valid.
            if (state is "FAILED" or "INCOMPLETE")
            {
                continue;
            }

            entries.Add(new NeighborEntry(ip, mac, device, state));
        }

        return entries;
    }
}
