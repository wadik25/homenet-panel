using HomeNet.Domain.Devices;
using HomeNet.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HomeNet.Web.Endpoints;

public enum DeviceStatus
{
    Online,
    Offline,
}

public sealed record DeviceDto(
    Guid Id,
    string Name,
    string Mac,
    bool HasPrivateMac,
    string? IpAddress,
    ConnectionType Connection,
    int? SignalDbm,
    string? Person,
    bool IsKnown,
    DeviceStatus Status,
    DateTimeOffset FirstSeen,
    DateTimeOffset LastSeen,
    long TodayDownloadBytes,
    long TodayUploadBytes);

public sealed record UsageHourDto(DateTimeOffset Hour, long DownloadBytes, long UploadBytes);

public sealed record UsageTodayDto(DateTimeOffset From, long DownloadBytes, long UploadBytes, IReadOnlyList<UsageHourDto> Hours);

public sealed record AlertDto(Guid Id, string Type, Guid DeviceId, string Device, DateTimeOffset CreatedAt);

public static class DeviceEndpoints
{
    public static IEndpointRouteBuilder MapDeviceEndpoints(this IEndpointRouteBuilder app)
    {
        var api = app.MapGroup("/api");
        api.MapGet("/devices", GetDevicesAsync);
        api.MapGet("/usage/today", GetUsageTodayAsync);
        api.MapGet("/alerts", GetOpenAlertsAsync);
        return app;
    }

    private static async Task<IReadOnlyList<DeviceDto>> GetDevicesAsync(HomeNetDbContext db, TimeProvider time, CancellationToken cancellationToken)
    {
        var now = time.GetUtcNow();
        var from = StartOfLocalDay(now, time.LocalTimeZone);
        var devices = await db.Devices.AsNoTracking().Include(d => d.Person).ToListAsync(cancellationToken);
        var usage = await db.UsageHours.AsNoTracking()
            .Where(u => u.HourStart >= from)
            .GroupBy(u => u.DeviceId)
            .Select(g => new { DeviceId = g.Key, Down = g.Sum(u => u.DownloadBytes), Up = g.Sum(u => u.UploadBytes) })
            .ToDictionaryAsync(u => u.DeviceId, cancellationToken);

        return devices
            .Select(d =>
            {
                usage.TryGetValue(d.Id, out var today);
                return new DeviceDto(
                    d.Id,
                    d.DisplayName,
                    d.Mac.ToString(),
                    d.HasPrivateMac,
                    d.LastIpAddress?.ToString(),
                    d.Connection,
                    d.SignalDbm,
                    d.Person?.Name,
                    d.IsKnown,
                    d.IsOnline(now) ? DeviceStatus.Online : DeviceStatus.Offline,
                    d.FirstSeen,
                    d.LastSeen,
                    today?.Down ?? 0,
                    today?.Up ?? 0);
            })
            .OrderBy(d => d.IsKnown)
            .ThenBy(d => d.Status)
            .ThenByDescending(d => d.TodayDownloadBytes)
            .ToList();
    }

    private static async Task<UsageTodayDto> GetUsageTodayAsync(HomeNetDbContext db, TimeProvider time, CancellationToken cancellationToken)
    {
        var from = StartOfLocalDay(time.GetUtcNow(), time.LocalTimeZone);
        // EF cannot translate OrderBy over a record constructor's property:
        // group and sort in the database, then map to the DTO in memory.
        var rows = await db.UsageHours.AsNoTracking()
            .Where(u => u.HourStart >= from)
            .GroupBy(u => u.HourStart)
            .Select(g => new { Hour = g.Key, Down = g.Sum(u => u.DownloadBytes), Up = g.Sum(u => u.UploadBytes) })
            .OrderBy(h => h.Hour)
            .ToListAsync(cancellationToken);
        var hours = rows.Select(r => new UsageHourDto(r.Hour, r.Down, r.Up)).ToList();

        return new UsageTodayDto(from, hours.Sum(h => h.DownloadBytes), hours.Sum(h => h.UploadBytes), hours);
    }

    private static async Task<IReadOnlyList<AlertDto>> GetOpenAlertsAsync(HomeNetDbContext db, CancellationToken cancellationToken)
    {
        var alerts = await db.Alerts.AsNoTracking()
            .Include(a => a.Device)
            .Where(a => a.ResolvedAt == null)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);

        return alerts.Select(a => new AlertDto(a.Id, a.Type.ToString(), a.DeviceId, a.Device?.DisplayName ?? string.Empty, a.CreatedAt)).ToList();
    }

    /// <summary>Midnight of the current local day, as UTC (usage is stored in UTC hours).</summary>
    internal static DateTimeOffset StartOfLocalDay(DateTimeOffset now, TimeZoneInfo zone)
    {
        var local = TimeZoneInfo.ConvertTime(now, zone);
        var midnight = new DateTime(local.Year, local.Month, local.Day, 0, 0, 0, DateTimeKind.Unspecified);
        return new DateTimeOffset(midnight, zone.GetUtcOffset(midnight)).ToUniversalTime();
    }
}
