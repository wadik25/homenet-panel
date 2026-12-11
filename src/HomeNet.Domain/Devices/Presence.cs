namespace HomeNet.Domain.Devices;

public static class Presence
{
    /// <summary>A device counts as offline when it has not been seen for this long.</summary>
    public static readonly TimeSpan OfflineAfter = TimeSpan.FromMinutes(5);

    public static bool IsOnline(DateTimeOffset lastSeen, DateTimeOffset now) => now - lastSeen <= OfflineAfter;
}
