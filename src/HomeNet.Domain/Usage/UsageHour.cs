namespace HomeNet.Domain.Usage;

/// <summary>Download and upload of one device within one hour (UTC).</summary>
public sealed class UsageHour
{
    private UsageHour()
    {
    }

    public Guid DeviceId { get; private set; }

    public DateTimeOffset HourStart { get; private set; }

    public long DownloadBytes { get; private set; }

    public long UploadBytes { get; private set; }

    public static UsageHour Start(Guid deviceId, DateTimeOffset at) =>
        new() { DeviceId = deviceId, HourStart = HourOf(at) };

    public static DateTimeOffset HourOf(DateTimeOffset at)
    {
        var utc = at.ToUniversalTime();
        return new DateTimeOffset(utc.Year, utc.Month, utc.Day, utc.Hour, 0, 0, TimeSpan.Zero);
    }

    public void Add(UsageDelta delta)
    {
        DownloadBytes += delta.DownloadBytes;
        UploadBytes += delta.UploadBytes;
    }
}
