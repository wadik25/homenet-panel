using HomeNet.Domain.Devices;
using HomeNet.Domain.Observations;
using HomeNet.Domain.People;

namespace HomeNet.Tests.Domain;

public class DeviceTests
{
    private static readonly DateTimeOffset Start = new(2026, 12, 8, 20, 0, 0, TimeSpan.Zero);
    private static readonly MacAddress Mac = MacAddress.Parse("6a:3f:91:2c:d4:c1");

    [Fact]
    public void A_discovered_device_is_unknown_until_the_owner_identifies_it()
    {
        var device = Device.Discover(Mac, Start);
        Assert.False(device.IsKnown);
        Assert.True(device.HasPrivateMac);

        device.Identify("Handy von Besuch", Person.Create("Gäste"));

        Assert.True(device.IsKnown);
        Assert.Equal("Handy von Besuch", device.DisplayName);
    }

    [Fact]
    public void Only_observations_with_presence_evidence_move_last_seen()
    {
        var device = Device.Discover(Mac, Start);
        var later = Start.AddMinutes(30);

        device.Observe(new DeviceSighting(Mac) { Name = "phone", IsPresent = false }, later);
        Assert.Equal(Start, device.LastSeen);
        Assert.Equal("phone", device.DisplayName);

        device.Observe(new DeviceSighting(Mac) { IsPresent = true }, later);
        Assert.Equal(later, device.LastSeen);
    }

    [Fact]
    public void Device_goes_offline_after_five_minutes_without_a_sighting()
    {
        var device = Device.Discover(Mac, Start);

        Assert.True(device.IsOnline(Start.AddMinutes(5)));
        Assert.False(device.IsOnline(Start.AddMinutes(5).AddSeconds(1)));
    }
}
