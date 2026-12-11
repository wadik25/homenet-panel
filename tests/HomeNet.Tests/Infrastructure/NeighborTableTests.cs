using System.Net;
using HomeNet.Infrastructure.Scanning;

namespace HomeNet.Tests.Infrastructure;

public class NeighborTableTests
{
    // Shape of `ip -4 -j neigh show` (addresses made up).
    private const string Sample = """
        [
          {"dst":"192.168.1.1","dev":"eno1","lladdr":"00:1a:2b:00:11:22","state":["REACHABLE"]},
          {"dst":"192.168.1.23","dev":"eno1","lladdr":"d2:81:7a:c4:3b:5e","state":["STALE"]},
          {"dst":"192.168.1.60","dev":"eno1","state":["FAILED"]},
          {"dst":"10.0.0.5","dev":"tun0","lladdr":"00:00:00:00:00:00","state":["REACHABLE"]}
        ]
        """;

    [Fact]
    public void Parses_entries_with_a_valid_mac_only()
    {
        var entries = NeighborTable.ParseJson(Sample);

        Assert.Equal(2, entries.Count);
        Assert.Equal(IPAddress.Parse("192.168.1.1"), entries[0].IpAddress);
        Assert.Equal("eno1", entries[0].Interface);
    }

    [Fact]
    public void Only_reachable_entries_count_as_present()
    {
        var entries = NeighborTable.ParseJson(Sample);

        Assert.True(entries[0].IsReachable);
        Assert.False(entries[1].IsReachable); // STALE can be hours old
    }

    [Fact]
    public void Empty_output_gives_no_entries()
    {
        Assert.Empty(NeighborTable.ParseJson(""));
    }
}
