using HomeNet.Domain.Alerts;
using HomeNet.Domain.Devices;

namespace HomeNet.Infrastructure.Panel;

// Read models for the API and the Blazor pages. They carry only what a screen shows,
// never the entities themselves.

public enum DeviceStatus
{
    Online,
    Offline,
}

public sealed record DeviceRow(
    Guid Id,
    string Name,
    string? ReportedName,
    string Mac,
    bool HasPrivateMac,
    string? IpAddress,
    ConnectionType Connection,
    int? SignalDbm,
    Guid? PersonId,
    string? Person,
    bool IsKnown,
    DeviceStatus Status,
    DateTimeOffset FirstSeen,
    DateTimeOffset LastSeen,
    long TodayDownloadBytes,
    long TodayUploadBytes);

public sealed record UsageHourRow(DateTimeOffset Hour, long DownloadBytes, long UploadBytes);

/// <summary>Usage since local midnight; <see cref="Hours"/> has one entry per hour, gaps filled with zero.</summary>
public sealed record UsageToday(DateTimeOffset From, long DownloadBytes, long UploadBytes, IReadOnlyList<UsageHourRow> Hours);

public sealed record AlertRow(
    Guid Id,
    AlertType Type,
    Guid DeviceId,
    string Device,
    string Mac,
    bool HasPrivateMac,
    string? IpAddress,
    ConnectionType Connection,
    DeviceStatus DeviceStatus,
    DateTimeOffset CreatedAt);

public sealed record PersonRow(
    Guid Id,
    string Name,
    int DeviceCount,
    int OnlineCount,
    long TodayDownloadBytes,
    long TodayUploadBytes,
    IReadOnlyList<string> Devices);

/// <summary>Everything the overview shows, loaded with one database context.</summary>
public sealed record PanelOverview(
    IReadOnlyList<DeviceRow> Devices,
    UsageToday Usage,
    IReadOnlyList<AlertRow> Alerts,
    DateTimeOffset? LastCollectedAt);

/// <summary>Numbers for the navigation rail.</summary>
public sealed record PanelCounts(int Devices, int People, int OpenAlerts);

public enum CommandStatus
{
    Ok,
    NotFound,
    Invalid,
}

/// <summary>Outcome of a change. <see cref="Error"/> is a German message the UI can show as is.</summary>
public sealed record CommandResult(CommandStatus Status, string? Error = null, Guid? Id = null)
{
    public bool Succeeded => Status == CommandStatus.Ok;

    public static CommandResult Ok(Guid? id = null) => new(CommandStatus.Ok, null, id);

    public static CommandResult NotFound(string error) => new(CommandStatus.NotFound, error);

    public static CommandResult Invalid(string error) => new(CommandStatus.Invalid, error);
}
