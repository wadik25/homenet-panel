using System.Globalization;
using System.Net;
using Grpc.Net.Client;
using HomeNet.Domain.Devices;
using HomeNet.Domain.Observations;
using HomeNet.Domain.Usage;
using HomeNet.Infrastructure.Configuration;
using HomeNet.Infrastructure.Starlink.Protos;
using Microsoft.Extensions.Options;

namespace HomeNet.Infrastructure.Starlink;

/// <summary>Asks the Starlink router which clients it knows, with names, signal and byte counters.</summary>
public sealed class StarlinkRouterSource : IDeviceSource, IDisposable
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

    private readonly GrpcChannel _channel;
    private readonly Protos.Device.DeviceClient _client;

    public StarlinkRouterSource(IOptions<HomeNetOptions> options)
    {
        ArgumentNullException.ThrowIfNull(options);
        var address = options.Value.StarlinkRouterAddress;
        // The router speaks plain HTTP/2 without TLS inside the home network.
        _channel = GrpcChannel.ForAddress(address.Contains("://", StringComparison.Ordinal) ? address : $"http://{address}");
        _client = new Protos.Device.DeviceClient(_channel);
    }

    public string Name => "starlink-router";

    public async Task<IReadOnlyList<NetworkObservation>> ObserveAsync(CancellationToken cancellationToken)
    {
        var request = new Request { WifiGetClients = new WifiGetClientsRequest() };
        var response = await _client.HandleAsync(request, deadline: DateTime.UtcNow.Add(Timeout), cancellationToken: cancellationToken);

        return response.WifiGetClients?.Clients
            .Select(Map)
            .OfType<NetworkObservation>()
            .ToList() ?? [];
    }

    internal static NetworkObservation? Map(WifiClient client)
    {
        // The controller entry is the router itself.
        if (client.Role == WifiClient.Types.Role.Controller)
        {
            return null;
        }

        // The router masks the last three bytes of client MACs ("aa:bb:cc:XX:XX:XX").
        MacAddress? mac = MacAddress.TryParse(client.MacAddress, out var full) ? full : null;
        var prefix = mac is null ? VisiblePrefix(client.MacAddress) : null;
        var ip = IPAddress.TryParse(client.IpAddress, out var parsed) ? parsed : null;
        if (mac is null && (prefix is null || ip is null))
        {
            return null; // nothing we could match it with
        }

        var connection = client.Iface switch
        {
            WifiClient.Types.Interface.Eth => ConnectionType.Ethernet,
            WifiClient.Types.Interface.Rf2Ghz => ConnectionType.Wifi24GHz,
            WifiClient.Types.Interface.Rf5Ghz or WifiClient.Types.Interface.Rf5GhzHigh => ConnectionType.Wifi5GHz,
            _ => ConnectionType.Unknown,
        };
        var isWifi = connection is ConnectionType.Wifi24GHz or ConnectionType.Wifi5GHz;
        var hasCounters = client.RxStats is not null && client.TxStats is not null && (client.RxStats.Bytes > 0 || client.TxStats.Bytes > 0);

        return new NetworkObservation(mac, ObservationSource.Router)
        {
            MacPrefix = prefix,
            IpAddress = ip,
            Name = string.IsNullOrWhiteSpace(client.GivenName) ? client.Name : client.GivenName,
            Connection = connection,
            SignalDbm = isWifi && client.SignalStrength < 0 ? (int)Math.Round(client.SignalStrength, MidpointRounding.AwayFromZero) : null,
            // Measured on a Starlink Gen 3 router: rx_stats grows when the client downloads, so the
            // router reports from the client's side. The values lag about 20-40 s behind.
            Counters = hasCounters ? new ByteCounters(Downloaded: ToLong(client.RxStats!.Bytes), Uploaded: ToLong(client.TxStats!.Bytes)) : null,
            // Cable clients stay in the list after they left; only an active Wi-Fi association proves presence.
            IsPresent = isWifi && client.AssociatedTimeS > 0,
        };
    }

    /// <summary>"aa:bb:cc:XX:XX:XX" becomes "aa:bb:cc"; null when not even one byte is visible.</summary>
    internal static string? VisiblePrefix(string masked)
    {
        var visible = masked.Split(':', '-')
            .TakeWhile(part => part.Length == 2 && part.All(char.IsAsciiHexDigit))
            .ToList();
        return visible.Count is > 0 and < 6 ? string.Join(':', visible).ToLowerInvariant() : null;
    }

    private static long ToLong(ulong value) => value > long.MaxValue ? long.MaxValue : (long)value;

    public void Dispose() => _channel.Dispose();

    public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"{Name} ({_channel.Target})");
}
