using HomeNet.Domain.Devices;

namespace HomeNet.Domain.Alerts;

public enum AlertType
{
    NewDevice = 1,
}

public sealed class Alert
{
    private Alert()
    {
    }

    public Guid Id { get; private set; }

    public AlertType Type { get; private set; }

    public Guid DeviceId { get; private set; }

    public Device? Device { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? ResolvedAt { get; private set; }

    public bool IsOpen => ResolvedAt is null;

    public static Alert NewDevice(Device device, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(device);
        return new Alert
        {
            Id = Guid.CreateVersion7(now),
            Type = AlertType.NewDevice,
            DeviceId = device.Id,
            Device = device,
            CreatedAt = now,
        };
    }

    public void Resolve(DateTimeOffset now) => ResolvedAt ??= now;
}
