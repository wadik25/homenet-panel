using System.Net;
using HomeNet.Domain.Observations;
using HomeNet.Domain.People;

namespace HomeNet.Domain.Devices;

public sealed class Device
{
    private Device()
    {
    }

    public Guid Id { get; private set; }

    public MacAddress Mac { get; private set; }

    /// <summary>Name the device reports to the router or network (e.g. "Maxims-iPhone").</summary>
    public string? ReportedName { get; private set; }

    /// <summary>Name the owner gave the device in the panel. Wins over the reported name.</summary>
    public string? CustomName { get; private set; }

    public IPAddress? LastIpAddress { get; private set; }

    public ConnectionType Connection { get; private set; }

    public int? SignalDbm { get; private set; }

    public Guid? PersonId { get; private set; }

    public Person? Person { get; private set; }

    /// <summary>False until the owner has identified the device. Unknown devices trigger an alert.</summary>
    public bool IsKnown { get; private set; }

    public DateTimeOffset FirstSeen { get; private set; }

    public DateTimeOffset LastSeen { get; private set; }

    public string DisplayName => CustomName ?? ReportedName ?? Mac.ToString();

    public bool HasPrivateMac => Mac.IsLocallyAdministered;

    public static Device Discover(MacAddress mac, DateTimeOffset now) => new()
    {
        Id = Guid.CreateVersion7(now),
        Mac = mac,
        FirstSeen = now,
        LastSeen = now,
        IsKnown = false,
    };

    /// <summary>
    /// Takes over what the sources reported. Only observations with presence evidence move
    /// <see cref="LastSeen"/>; the router also lists devices that left a while ago.
    /// </summary>
    public void Observe(DeviceSighting observation, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(observation);

        if (observation.IsPresent && now > LastSeen)
        {
            LastSeen = now;
        }

        if (observation.IpAddress is not null)
        {
            LastIpAddress = observation.IpAddress;
        }

        if (!string.IsNullOrWhiteSpace(observation.Name))
        {
            ReportedName = observation.Name.Trim();
        }

        if (observation.Connection != ConnectionType.Unknown)
        {
            Connection = observation.Connection;
            SignalDbm = observation.Connection == ConnectionType.Ethernet ? null : observation.SignalDbm ?? SignalDbm;
        }
    }

    /// <summary>Longest name the owner can give a device.</summary>
    public const int MaxNameLength = 100;

    /// <summary>The owner names the device and assigns it to a person (or to nobody).</summary>
    public void Identify(string? customName, Person? person)
    {
        var name = string.IsNullOrWhiteSpace(customName) ? null : customName.Trim();
        if (name?.Length > MaxNameLength)
        {
            throw new ArgumentException($"A device name has at most {MaxNameLength} characters.", nameof(customName));
        }

        CustomName = name;
        Person = person;
        PersonId = person?.Id;
        IsKnown = true;
    }

    public bool IsOnline(DateTimeOffset now) => Presence.IsOnline(LastSeen, now);
}
