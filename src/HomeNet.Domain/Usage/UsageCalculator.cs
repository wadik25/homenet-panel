namespace HomeNet.Domain.Usage;

public static class UsageCalculator
{
    /// <summary>
    /// Usage between two counter readings. Without a previous reading there is no baseline yet,
    /// so nothing is counted. A counter smaller than before means the device reconnected and the
    /// counter restarted at zero: then the whole new value is usage since the reconnect.
    /// </summary>
    public static UsageDelta Between(ByteCounters? previous, ByteCounters current)
    {
        if (previous is not { } before)
        {
            return default;
        }

        return new UsageDelta(
            DownloadBytes: Delta(before.Downloaded, current.Downloaded),
            UploadBytes: Delta(before.Uploaded, current.Uploaded));
    }

    private static long Delta(long before, long now) => now >= before ? now - before : now;
}
