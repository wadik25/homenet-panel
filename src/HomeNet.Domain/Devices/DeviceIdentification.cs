using HomeNet.Domain.Alerts;
using HomeNet.Domain.People;

namespace HomeNet.Domain.Devices;

/// <summary>
/// Identifying a device answers its "new device" alerts: once the owner knows what it is,
/// there is nothing left to warn about.
/// </summary>
public static class DeviceIdentification
{
    public static void Identify(Device device, string? customName, Person? person, IEnumerable<Alert> alerts, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(device);
        ArgumentNullException.ThrowIfNull(alerts);

        device.Identify(customName, person);
        foreach (var alert in alerts.Where(a => a.DeviceId == device.Id && a.IsOpen))
        {
            alert.Resolve(now);
        }
    }
}
