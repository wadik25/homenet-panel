using System.Collections.Concurrent;

namespace HomeNet.Infrastructure.Collection;

/// <summary>Result of the last query of one data source.</summary>
public sealed record SourceStatus(string Name, bool Succeeded, int Observations, DateTimeOffset At);

/// <summary>
/// Raised after every collector run and after every change the owner makes, so open
/// pages can reload instead of polling the database. Also remembers how each source did.
/// </summary>
public sealed class CollectionSignal
{
    private readonly ConcurrentDictionary<string, SourceStatus> _sources = new();

    public event Action? Changed;

    /// <summary>End of the last collector run, null until the first one.</summary>
    public DateTimeOffset? LastCollectedAt { get; private set; }

    /// <summary>Status per source name (e.g. "network-scan", "starlink-router").</summary>
    public IReadOnlyDictionary<string, SourceStatus> Sources => _sources;

    public void Report(SourceStatus status)
    {
        ArgumentNullException.ThrowIfNull(status);
        _sources[status.Name] = status;
    }

    public void Collected(DateTimeOffset at)
    {
        LastCollectedAt = at;
        Raise();
    }

    public void Raise() => Changed?.Invoke();
}
