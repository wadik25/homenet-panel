namespace HomeNet.Domain.Usage;

/// <summary>The last counter reading per device; the next reading is compared against it.</summary>
public sealed class CounterSnapshot
{
    private CounterSnapshot()
    {
    }

    public Guid DeviceId { get; private set; }

    public long Downloaded { get; private set; }

    public long Uploaded { get; private set; }

    public DateTimeOffset TakenAt { get; private set; }

    public ByteCounters Counters => new(Downloaded, Uploaded);

    public static CounterSnapshot Create(Guid deviceId, ByteCounters counters, DateTimeOffset now)
    {
        var snapshot = new CounterSnapshot { DeviceId = deviceId };
        snapshot.Update(counters, now);
        return snapshot;
    }

    public void Update(ByteCounters counters, DateTimeOffset now)
    {
        Downloaded = counters.Downloaded;
        Uploaded = counters.Uploaded;
        TakenAt = now;
    }
}
