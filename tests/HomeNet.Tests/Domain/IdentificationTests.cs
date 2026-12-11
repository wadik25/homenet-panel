using HomeNet.Domain.Alerts;
using HomeNet.Domain.Devices;
using HomeNet.Domain.People;

namespace HomeNet.Tests.Domain;

public class IdentificationTests
{
    private static readonly DateTimeOffset Start = new(2026, 12, 11, 18, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Identifying_a_device_closes_its_open_new_device_alerts_but_not_those_of_others()
    {
        var device = Device.Discover(MacAddress.Parse("6a:3f:91:2c:d4:c1"), Start);
        var other = Device.Discover(MacAddress.Parse("6a:3f:91:2c:d4:c2"), Start);
        var own = Alert.NewDevice(device, Start);
        var foreign = Alert.NewDevice(other, Start);
        var later = Start.AddMinutes(10);

        DeviceIdentification.Identify(device, "Drucker", null, [own, foreign], later);

        Assert.True(device.IsKnown);
        Assert.False(own.IsOpen);
        Assert.Equal(later, own.ResolvedAt);
        Assert.True(foreign.IsOpen);
    }

    [Fact]
    public void An_already_resolved_alert_keeps_its_original_time()
    {
        var device = Device.Discover(MacAddress.Parse("6a:3f:91:2c:d4:c1"), Start);
        var alert = Alert.NewDevice(device, Start);
        alert.Resolve(Start.AddMinutes(1));

        DeviceIdentification.Identify(device, null, null, [alert], Start.AddHours(1));

        Assert.Equal(Start.AddMinutes(1), alert.ResolvedAt);
    }

    [Fact]
    public void Identifying_assigns_the_person_and_an_empty_name_falls_back_to_the_reported_one()
    {
        var device = Device.Discover(MacAddress.Parse("6a:3f:91:2c:d4:c1"), Start);
        var anna = Person.Create("  Anna ");

        device.Identify("   ", anna);

        Assert.Equal("Anna", anna.Name);
        Assert.Equal(anna.Id, device.PersonId);
        Assert.Null(device.CustomName);
        Assert.Equal("6a:3f:91:2c:d4:c1", device.DisplayName);
    }

    [Fact]
    public void Names_that_are_too_long_are_rejected()
    {
        var device = Device.Discover(MacAddress.Parse("6a:3f:91:2c:d4:c1"), Start);

        Assert.Throws<ArgumentException>(() => device.Identify(new string('x', Device.MaxNameLength + 1), null));
        Assert.Throws<ArgumentException>(() => Person.Create(new string('x', Person.MaxNameLength + 1)));
        Assert.Throws<ArgumentException>(() => Person.Create(" "));
        Assert.False(device.IsKnown);
    }
}
