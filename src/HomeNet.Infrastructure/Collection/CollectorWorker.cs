using HomeNet.Domain.Observations;
using HomeNet.Infrastructure.Configuration;
using HomeNet.Infrastructure.Tracking;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HomeNet.Infrastructure.Collection;

/// <summary>Runs every <see cref="HomeNetOptions.ScanInterval"/>: ask all sources, merge, store.</summary>
public sealed partial class CollectorWorker(
    IServiceScopeFactory scopes,
    IEnumerable<IDeviceSource> sources,
    IOptions<HomeNetOptions> options,
    TimeProvider time,
    CollectionSignal signal,
    ILogger<CollectorWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(options.Value.ScanInterval, time);
        do
        {
            await RunOnceAsync(stoppingToken);
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    public async Task RunOnceAsync(CancellationToken cancellationToken)
    {
        // Sources run in parallel; one failing source (router offline) must not stop the others.
        var results = await Task.WhenAll(sources.Select(source => ObserveSafelyAsync(source, cancellationToken)));
        var merged = ObservationMerger.Merge(results.SelectMany(r => r));

        await using var scope = scopes.CreateAsyncScope();
        var tracker = scope.ServiceProvider.GetRequiredService<DeviceTracker>();
        var result = await tracker.ApplyAsync(merged, time.GetUtcNow(), cancellationToken);

        LogRun(logger, result.DevicesSeen, result.NewDevices, result.DownloadBytes / 1_000_000.0, result.UploadBytes / 1_000_000.0);
        signal.Collected(time.GetUtcNow());
    }

    private async Task<IReadOnlyList<NetworkObservation>> ObserveSafelyAsync(IDeviceSource source, CancellationToken cancellationToken)
    {
        try
        {
            var observations = await source.ObserveAsync(cancellationToken);
            LogSourceResult(logger, source.Name, observations.Count);
            signal.Report(new SourceStatus(source.Name, true, observations.Count, time.GetUtcNow()));
            return observations;
        }
        catch (Exception exception) when (exception is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            LogSourceFailed(logger, exception, source.Name);
            signal.Report(new SourceStatus(source.Name, false, 0, time.GetUtcNow()));
            return [];
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Collected: {Seen} devices online, {New} new, {DownloadMb:F1} MB down, {UploadMb:F1} MB up")]
    private static partial void LogRun(ILogger logger, int seen, int @new, double downloadMb, double uploadMb);

    [LoggerMessage(Level = LogLevel.Debug, Message = "Source {Source} returned {Count} observations")]
    private static partial void LogSourceResult(ILogger logger, string source, int count);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Source {Source} failed")]
    private static partial void LogSourceFailed(ILogger logger, Exception exception, string source);
}
