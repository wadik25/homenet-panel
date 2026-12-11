using HomeNet.Domain.Devices;
using HomeNet.Domain.Usage;
using HomeNet.Infrastructure.Collection;
using HomeNet.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HomeNet.Infrastructure.Panel;

/// <summary>Everything the panel reads. Each call uses its own short-lived database context.</summary>
public sealed class PanelQueries(IDbContextFactory<HomeNetDbContext> contexts, TimeProvider time, CollectionSignal signal)
{
    public async Task<PanelCounts> GetCountsAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await contexts.CreateDbContextAsync(cancellationToken);
        return new PanelCounts(
            await db.Devices.CountAsync(cancellationToken),
            await db.People.CountAsync(cancellationToken),
            await db.Alerts.CountAsync(a => a.ResolvedAt == null, cancellationToken));
    }

    public async Task<IReadOnlyList<DeviceRow>> GetDevicesAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await contexts.CreateDbContextAsync(cancellationToken);
        return await LoadDevicesAsync(db, time.GetUtcNow(), cancellationToken);
    }

    public async Task<UsageToday> GetUsageTodayAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await contexts.CreateDbContextAsync(cancellationToken);
        return await LoadUsageTodayAsync(db, time.GetUtcNow(), cancellationToken);
    }

    public async Task<IReadOnlyList<AlertRow>> GetOpenAlertsAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await contexts.CreateDbContextAsync(cancellationToken);
        return await LoadOpenAlertsAsync(db, time.GetUtcNow(), cancellationToken);
    }

    public async Task<IReadOnlyList<PersonRow>> GetPeopleAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await contexts.CreateDbContextAsync(cancellationToken);
        var people = await db.People.AsNoTracking().OrderBy(p => p.Name).ToListAsync(cancellationToken);
        var devices = await LoadDevicesAsync(db, time.GetUtcNow(), cancellationToken);
        var byPerson = devices.Where(d => d.PersonId is not null).ToLookup(d => d.PersonId!.Value);

        return people
            .Select(p =>
            {
                var own = byPerson[p.Id].ToList();
                return new PersonRow(
                    p.Id,
                    p.Name,
                    own.Count,
                    own.Count(d => d.Status == DeviceStatus.Online),
                    own.Sum(d => d.TodayDownloadBytes),
                    own.Sum(d => d.TodayUploadBytes),
                    own.Select(d => d.Name).ToList());
            })
            .ToList();
    }

    public async Task<PanelOverview> GetOverviewAsync(CancellationToken cancellationToken = default)
    {
        var now = time.GetUtcNow();
        await using var db = await contexts.CreateDbContextAsync(cancellationToken);
        var devices = await LoadDevicesAsync(db, now, cancellationToken);
        var usage = await LoadUsageTodayAsync(db, now, cancellationToken);
        var alerts = await LoadOpenAlertsAsync(db, now, cancellationToken);
        return new PanelOverview(devices, usage, alerts, signal.LastCollectedAt);
    }

    /// <summary>Midnight in the server's time zone, as an absolute point in time (UTC).</summary>
    public static DateTimeOffset StartOfLocalDay(DateTimeOffset now, TimeZoneInfo zone)
    {
        ArgumentNullException.ThrowIfNull(zone);
        var local = TimeZoneInfo.ConvertTime(now, zone);
        var midnight = local.Date;
        // PostgreSQL's timestamptz only takes UTC values from Npgsql.
        return new DateTimeOffset(midnight, zone.GetUtcOffset(midnight)).ToUniversalTime();
    }

    private async Task<List<DeviceRow>> LoadDevicesAsync(HomeNetDbContext db, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var from = StartOfLocalDay(now, time.LocalTimeZone);
        var devices = await db.Devices.AsNoTracking().Include(d => d.Person).ToListAsync(cancellationToken);
        var usage = await db.UsageHours.AsNoTracking()
            .Where(u => u.HourStart >= from)
            .GroupBy(u => u.DeviceId)
            .Select(g => new { DeviceId = g.Key, Down = g.Sum(u => u.DownloadBytes), Up = g.Sum(u => u.UploadBytes) })
            .ToDictionaryAsync(u => u.DeviceId, cancellationToken);

        // Unknown devices first (they need attention), then online before offline, then by usage.
        return devices
            .Select(d =>
            {
                usage.TryGetValue(d.Id, out var today);
                return new DeviceRow(
                    d.Id,
                    d.DisplayName,
                    d.ReportedName,
                    d.Mac.ToString(),
                    d.HasPrivateMac,
                    d.LastIpAddress?.ToString(),
                    d.Connection,
                    d.SignalDbm,
                    d.PersonId,
                    d.Person?.Name,
                    d.IsKnown,
                    StatusOf(d, now),
                    d.FirstSeen,
                    d.LastSeen,
                    today?.Down ?? 0,
                    today?.Up ?? 0);
            })
            .OrderBy(d => d.IsKnown)
            .ThenBy(d => d.Status)
            .ThenByDescending(d => d.TodayDownloadBytes + d.TodayUploadBytes)
            .ToList();
    }

    private async Task<UsageToday> LoadUsageTodayAsync(HomeNetDbContext db, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var from = StartOfLocalDay(now, time.LocalTimeZone);

        // EF cannot translate OrderBy over a record constructor's property:
        // group and sort in the database, then map in memory.
        var rows = await db.UsageHours.AsNoTracking()
            .Where(u => u.HourStart >= from)
            .GroupBy(u => u.HourStart)
            .Select(g => new { Hour = g.Key, Down = g.Sum(u => u.DownloadBytes), Up = g.Sum(u => u.UploadBytes) })
            .ToDictionaryAsync(r => r.Hour, cancellationToken);

        // One entry per hour from midnight to now, so a chart never has to guess about gaps.
        var hours = new List<UsageHourRow>();
        for (var hour = UsageHour.HourOf(from); hour <= now; hour = hour.AddHours(1))
        {
            hours.Add(rows.TryGetValue(hour, out var row)
                ? new UsageHourRow(hour, row.Down, row.Up)
                : new UsageHourRow(hour, 0, 0));
        }

        return new UsageToday(from, hours.Sum(h => h.DownloadBytes), hours.Sum(h => h.UploadBytes), hours);
    }

    private static async Task<List<AlertRow>> LoadOpenAlertsAsync(HomeNetDbContext db, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var alerts = await db.Alerts.AsNoTracking()
            .Include(a => a.Device)
            .Where(a => a.ResolvedAt == null)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);

        return alerts
            .Where(a => a.Device is not null)
            .Select(a => new AlertRow(
                a.Id,
                a.Type,
                a.DeviceId,
                a.Device!.DisplayName,
                a.Device.Mac.ToString(),
                a.Device.HasPrivateMac,
                a.Device.LastIpAddress?.ToString(),
                a.Device.Connection,
                StatusOf(a.Device, now),
                a.CreatedAt))
            .ToList();
    }

    private static DeviceStatus StatusOf(Device device, DateTimeOffset now) =>
        device.IsOnline(now) ? DeviceStatus.Online : DeviceStatus.Offline;
}
