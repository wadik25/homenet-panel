using HomeNet.Domain.Devices;
using HomeNet.Domain.Usage;
using HomeNet.Infrastructure.Starlink;
using HomeNet.Infrastructure.Starlink.Protos;

namespace HomeNet.Tests.Infrastructure;

public class StarlinkMappingTests
{
    [Fact]
    public void Maps_a_wifi_client_with_counters_and_presence()
    {
        var client = new WifiClient
        {
            Name = "Pixel-8",
            MacAddress = "8e:12:4d:f0:a6:39",
            IpAddress = "192.168.1.27",
            SignalStrength = -63.4f,
            Iface = WifiClient.Types.Interface.Rf2Ghz,
            Role = WifiClient.Types.Role.Client,
            AssociatedTimeS = 120,
            RxStats = new WifiClient.Types.RxStats { Bytes = 9_000 },
            TxStats = new WifiClient.Types.TxStats { Bytes = 1_000 },
        };

        var observation = StarlinkRouterSource.Map(client);

        Assert.NotNull(observation);
        Assert.Equal("Pixel-8", observation.Name);
        Assert.Equal(ConnectionType.Wifi24GHz, observation.Connection);
        Assert.Equal(-63, observation.SignalDbm);
        // rx is what the client downloaded, tx what it uploaded
        Assert.Equal(new ByteCounters(Downloaded: 9_000, Uploaded: 1_000), observation.Counters);
        Assert.True(observation.IsPresent);
    }

    [Fact]
    public void A_cable_client_is_no_proof_of_presence()
    {
        var observation = StarlinkRouterSource.Map(new WifiClient { MacAddress = "a8:a1:59:3e:10:72", Iface = WifiClient.Types.Interface.Eth, Role = WifiClient.Types.Role.Client });

        Assert.NotNull(observation);
        Assert.False(observation.IsPresent);
        Assert.Null(observation.Counters);
    }

    [Fact]
    public void Keeps_the_visible_prefix_of_a_masked_mac()
    {
        var observation = StarlinkRouterSource.Map(new WifiClient
        {
            MacAddress = "8e:12:4d:XX:XX:XX",
            IpAddress = "192.168.1.27",
            Iface = WifiClient.Types.Interface.Rf2Ghz,
            Role = WifiClient.Types.Role.Client,
        });

        Assert.NotNull(observation);
        Assert.Null(observation.Mac);
        Assert.Equal("8e:12:4d", observation.MacPrefix);
    }

    [Fact]
    public void Skips_the_router_itself()
    {
        Assert.Null(StarlinkRouterSource.Map(new WifiClient { MacAddress = "00:1a:2b:00:11:22", Role = WifiClient.Types.Role.Controller }));
    }
}
