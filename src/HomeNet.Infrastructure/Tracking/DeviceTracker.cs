using HomeNet.Domain.Alerts;
using HomeNet.Domain.Devices;
using HomeNet.Domain.Observations;
using System.Net;
using HomeNet.Domain.Usage;
using HomeNet.Infrastructure.Configuration;
using HomeNet.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace HomeNet.Infrastructure.Tracking;

public sealed record TrackingResult(int DevicesSeen, int NewDevices, long DownloadBytes, long UploadBytes);

/// <summary>Writes one collection run into the database: devices, new-device alerts and usage.</summary>
public sealed class DeviceTracker(HomeNetDbContext db, IOptions<HomeNetOptions> options)
{
    /// <summary>Name the router gets when the panel recognises it by its configured address.</summary>
    public const string RouterName = "Starlink-Router";

    // The router's own address is configured, so it is known from the start and never an intruder.
    private readonly IPAddress? _router = IPAddress.TryParse(options.Value.StarlinkRouterAddress.Split(':')[0], out var ip) ? ip : null;

    public async Task<TrackingResult> ApplyAsync(IReadOnlyList<DeviceSighting> observations, DateTimeOffset now, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(observations);

        // A home network has a few dozen devices, so loading them all is simpler than per-MAC queries.
        var devices = (await db.Devices.ToListAsync(cancellationToken)).ToDictionary(d => d.Mac);
        var snapshots = await db.CounterSnapshots.ToDictionaryAsync(s => s.DeviceId, cancellationToken);
        var hourStart = UsageHour.HourOf(now);
        var hours = await db.UsageHours.Where(u => u.HourStart == hourStart).ToDictionaryAsync(u => u.DeviceId, cancellationToken);

        int seen = 0, added = 0;
        long download = 0, upload = 0;

        foreach (var observation in observations)
        {
            if (!devices.TryGetValue(observation.Mac, out var device))
            {
                if (!observation.IsPresent)
                {
                    continue; // only listed by the router, never actually seen on the network
                }

                device = Device.Discover(observation.Mac, now);
                devices.Add(device.Mac, device);
                db.Devices.Add(device);
                if (IsRouter(observation))
                {
                    device.Identify(RouterName, null);
                }
                else
                {
                    db.Alerts.Add(Alert.NewDevice(device, now));
                    added++;
                }
            }
            else if (!device.IsKnown && IsRouter(observation))
            {
                // Seen before this rule existed: identify it now and close its alert.
                var open = await db.Alerts.Where(a => a.DeviceId == device.Id && a.ResolvedAt == null).ToListAsync(cancellationToken);
                DeviceIdentification.Identify(device, RouterName, null, open, now);
            }

            device.Observe(observation, now);
            if (observation.IsPresent)
            {
                seen++;
            }

            if (observation.Counters is not { } counters)
            {
                continue;
            }

            snapshots.TryGetValue(device.Id, out var snapshot);
            var delta = UsageCalculator.Between(snapshot?.Counters, counters);

            if (snapshot is null)
            {
                snapshot = CounterSnapshot.Create(device.Id, counters, now);
                snapshots.Add(device.Id, snapshot);
                db.CounterSnapshots.Add(snapshot);
            }
            else
            {
                snapshot.Update(counters, now);
            }

            if (delta.IsEmpty)
            {
                continue;
            }

            if (!hours.TryGetValue(device.Id, out var hour))
            {
                hour = UsageHour.Start(device.Id, now);
                hours.Add(device.Id, hour);
                db.UsageHours.Add(hour);
            }

            hour.Add(delta);
            download += delta.DownloadBytes;
            upload += delta.UploadBytes;
        }

        await db.SaveChangesAsync(cancellationToken);
        return new TrackingResult(seen, added, download, upload);
    }

    private bool IsRouter(DeviceSighting observation) =>
        _router is not null && observation.IpAddress is not null && observation.IpAddress.Equals(_router);
}
