namespace HomeNet.Domain.Usage;

/// <summary>
/// Running byte counters of one connection, seen from the device: what it downloaded and uploaded
/// since it connected. They start at zero on every new connection.
/// </summary>
public readonly record struct ByteCounters(long Downloaded, long Uploaded);

public readonly record struct UsageDelta(long DownloadBytes, long UploadBytes)
{
    public bool IsEmpty => DownloadBytes == 0 && UploadBytes == 0;
}
