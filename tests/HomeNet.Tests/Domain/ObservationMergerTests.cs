using System.Net;
using HomeNet.Domain.Devices;
using HomeNet.Domain.Observations;
using HomeNet.Domain.Usage;

namespace HomeNet.Tests.Domain;

public class ObservationMergerTests
{
    private static readonly MacAddress Phone = MacAddress.Parse("d2:81:7a:c4:3b:5e");
    private static readonly MacAddress Printer = MacAddress.Parse("9c:7b:ef:54:30:aa");

    [Fact]
    public void Combines_scan_and_router_into_one_observation_per_mac()
    {
        var merged = ObservationMerger.Merge(
        [
            new NetworkObservation(Phone, ObservationSource.NetworkScan) { IpAddress = IPAddress.Parse("192.168.1.23"), IsPresent = true },
            new NetworkObservation(Phone, ObservationSource.Router)
            {
                IpAddress = IPAddress.Parse("192.168.1.99"),
                Name = "Maxims-iPhone",
                Connection = ConnectionType.Wifi5GHz,
                SignalDbm = -52,
                Counters = new ByteCounters(1, 2),
            },
            new NetworkObservation(Printer, ObservationSource.Router) { Name = "HP" },
        ]);

        Assert.Equal(2, merged.Count);
        var phone = Assert.Single(merged, o => o.Mac == Phone);
        Assert.Equal(IPAddress.Parse("192.168.1.23"), phone.IpAddress); // scan wins for the IP
        Assert.Equal("Maxims-iPhone", phone.Name);
        Assert.Equal(ConnectionType.Wifi5GHz, phone.Connection);
        Assert.Equal(-52, phone.SignalDbm);
        Assert.Equal(new ByteCounters(1, 2), phone.Counters);
        Assert.True(phone.IsPresent);

        Assert.False(Assert.Single(merged, o => o.Mac == Printer).IsPresent);
    }

    [Fact]
    public void Resolves_a_masked_router_mac_through_ip_and_prefix()
    {
        var merged = ObservationMerger.Merge(
        [
            new NetworkObservation(Phone, ObservationSource.NetworkScan) { IpAddress = IPAddress.Parse("192.168.1.23"), IsPresent = true },
            new NetworkObservation(null, ObservationSource.Router)
            {
                MacPrefix = "d2:81:7a",
                IpAddress = IPAddress.Parse("192.168.1.23"),
                Name = "Maxims-iPhone",
                Counters = new ByteCounters(10, 20),
            },
        ]);

        var phone = Assert.Single(merged);
        Assert.Equal(Phone, phone.Mac);
        Assert.Equal("Maxims-iPhone", phone.Name);
        Assert.Equal(new ByteCounters(10, 20), phone.Counters);
    }

    [Fact]
    public void Drops_a_masked_router_mac_when_prefix_or_ip_do_not_match()
    {
        var merged = ObservationMerger.Merge(
        [
            new NetworkObservation(Phone, ObservationSource.NetworkScan) { IpAddress = IPAddress.Parse("192.168.1.23"), IsPresent = true },
            new NetworkObservation(null, ObservationSource.Router) { MacPrefix = "aa:bb:cc", IpAddress = IPAddress.Parse("192.168.1.23"), Name = "other" },
            new NetworkObservation(null, ObservationSource.Router) { MacPrefix = "d2:81:7a", IpAddress = IPAddress.Parse("192.168.1.80"), Name = "moved" },
        ]);

        var phone = Assert.Single(merged);
        Assert.Null(phone.Name);
    }
}
