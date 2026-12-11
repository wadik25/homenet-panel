using HomeNet.Domain.Devices;
using HomeNet.Domain.People;
using HomeNet.Infrastructure.Collection;
using HomeNet.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HomeNet.Infrastructure.Panel;

/// <summary>
/// Everything the owner can change. Rules live in the domain; this class loads, applies,
/// saves and tells open pages that something changed.
/// </summary>
public sealed class PanelCommands(IDbContextFactory<HomeNetDbContext> contexts, TimeProvider time, CollectionSignal signal)
{
    /// <summary>Names a device, assigns it to a person (or nobody) and closes its "new device" alerts.</summary>
    public async Task<CommandResult> IdentifyDeviceAsync(Guid deviceId, string? name, Guid? personId, CancellationToken cancellationToken = default)
    {
        if (name?.Trim().Length > Device.MaxNameLength)
        {
            return CommandResult.Invalid($"Der Name darf höchstens {Device.MaxNameLength} Zeichen haben.");
        }

        await using var db = await contexts.CreateDbContextAsync(cancellationToken);
        var device = await db.Devices.FindAsync([deviceId], cancellationToken);
        if (device is null)
        {
            return CommandResult.NotFound("Dieses Gerät gibt es nicht.");
        }

        Person? person = null;
        if (personId is { } id)
        {
            person = await db.People.FindAsync([id], cancellationToken);
            if (person is null)
            {
                return CommandResult.Invalid("Diese Person gibt es nicht mehr.");
            }
        }

        var alerts = await db.Alerts.Where(a => a.DeviceId == deviceId && a.ResolvedAt == null).ToListAsync(cancellationToken);
        DeviceIdentification.Identify(device, name, person, alerts, time.GetUtcNow());
        await db.SaveChangesAsync(cancellationToken);
        signal.Raise();
        return CommandResult.Ok(device.Id);
    }

    public async Task<CommandResult> CreatePersonAsync(string name, CancellationToken cancellationToken = default)
    {
        if (Validate(name) is { } error)
        {
            return error;
        }

        await using var db = await contexts.CreateDbContextAsync(cancellationToken);
        if (await NameTakenAsync(db, name, except: null, cancellationToken))
        {
            return Taken(name);
        }

        var person = Person.Create(name);
        db.People.Add(person);
        await db.SaveChangesAsync(cancellationToken);
        signal.Raise();
        return CommandResult.Ok(person.Id);
    }

    public async Task<CommandResult> RenamePersonAsync(Guid personId, string name, CancellationToken cancellationToken = default)
    {
        if (Validate(name) is { } error)
        {
            return error;
        }

        await using var db = await contexts.CreateDbContextAsync(cancellationToken);
        var person = await db.People.FindAsync([personId], cancellationToken);
        if (person is null)
        {
            return CommandResult.NotFound("Diese Person gibt es nicht.");
        }

        if (await NameTakenAsync(db, name, except: personId, cancellationToken))
        {
            return Taken(name);
        }

        person.Rename(name);
        await db.SaveChangesAsync(cancellationToken);
        signal.Raise();
        return CommandResult.Ok(person.Id);
    }

    /// <summary>Removes a person. Their devices stay known, just without an owner (ON DELETE SET NULL).</summary>
    public async Task<CommandResult> DeletePersonAsync(Guid personId, CancellationToken cancellationToken = default)
    {
        await using var db = await contexts.CreateDbContextAsync(cancellationToken);
        var deleted = await db.People.Where(p => p.Id == personId).ExecuteDeleteAsync(cancellationToken);
        if (deleted == 0)
        {
            return CommandResult.NotFound("Diese Person gibt es nicht.");
        }

        signal.Raise();
        return CommandResult.Ok(personId);
    }

    /// <summary>Closes an alert without identifying the device, e.g. a guest's phone.</summary>
    public async Task<CommandResult> ResolveAlertAsync(Guid alertId, CancellationToken cancellationToken = default)
    {
        await using var db = await contexts.CreateDbContextAsync(cancellationToken);
        var alert = await db.Alerts.FindAsync([alertId], cancellationToken);
        if (alert is null)
        {
            return CommandResult.NotFound("Diese Warnung gibt es nicht.");
        }

        alert.Resolve(time.GetUtcNow());
        await db.SaveChangesAsync(cancellationToken);
        signal.Raise();
        return CommandResult.Ok(alert.Id);
    }

    private static CommandResult? Validate(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return CommandResult.Invalid("Bitte einen Namen eingeben.");
        }

        return name.Trim().Length > Person.MaxNameLength
            ? CommandResult.Invalid($"Der Name darf höchstens {Person.MaxNameLength} Zeichen haben.")
            : null;
    }

    private static Task<bool> NameTakenAsync(HomeNetDbContext db, string name, Guid? except, CancellationToken cancellationToken)
    {
        // ILIKE compares case-insensitively; % and _ are escaped so they match literally.
        var pattern = name.Trim().Replace(@"\", @"\\", StringComparison.Ordinal)
            .Replace("%", @"\%", StringComparison.Ordinal)
            .Replace("_", @"\_", StringComparison.Ordinal);
        return db.People.AnyAsync(p => EF.Functions.ILike(p.Name, pattern, @"\") && p.Id != except, cancellationToken);
    }

    private static CommandResult Taken(string name) => CommandResult.Invalid($"„{name.Trim()}“ gibt es schon.");
}
