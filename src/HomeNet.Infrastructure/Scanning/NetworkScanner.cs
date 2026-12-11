using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using HomeNet.Domain.Devices;
using HomeNet.Domain.Observations;
using HomeNet.Infrastructure.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HomeNet.Infrastructure.Scanning;

/// <summary>
/// Finds devices without root rights: a tiny UDP packet to every address makes the kernel resolve
/// it via ARP. Devices answer ARP even when they ignore ping. Afterwards the neighbour table tells
/// which IP belongs to which MAC address and whether the device answered.
/// </summary>
public sealed partial class NetworkScanner(IOptions<HomeNetOptions> options, ILogger<NetworkScanner> logger) : IDeviceSource
{
    private static readonly byte[] ProbePayload = [0];
    private static readonly TimeSpan FirstReadDelay = TimeSpan.FromSeconds(1.5);

    public string Name => "network-scan";

    public async Task<IReadOnlyList<NetworkObservation>> ObserveAsync(CancellationToken cancellationToken)
    {
        var settings = options.Value;
        var subnet = Ipv4Subnet.Parse(settings.ScanSubnet);

        await ProbeAsync(subnet, cancellationToken);

        // Read twice: right after probing, entries confirmed in the last ~30 s are still REACHABLE.
        // Entries that were STALE get re-checked by the kernel about 5 s after our packet and are
        // REACHABLE (or FAILED) by the second read. A device counts if either read confirms it.
        await Task.Delay(FirstReadDelay, cancellationToken);
        var early = NeighborTable.ParseJson(await ReadNeighborTableAsync(cancellationToken));
        await Task.Delay(settings.NeighborSettleTime - FirstReadDelay, cancellationToken);
        var late = NeighborTable.ParseJson(await ReadNeighborTableAsync(cancellationToken));

        // Unconfirmed entries (STALE, PROBE) are still reported: they tell which MAC sits behind which
        // IP, which the router data needs. Phones in power-save mode often answer too slowly to be
        // confirmed here; the router's Wi-Fi association then proves their presence instead.
        var observations = late.Concat(early)
            .Where(e => subnet.Contains(e.IpAddress))
            .GroupBy(e => e.Mac)
            .Select(g => new NetworkObservation(g.Key, ObservationSource.NetworkScan)
            {
                IpAddress = g.First().IpAddress,
                IsPresent = g.Any(e => e.IsReachable),
            })
            .ToList();

        // The PC running the panel never shows up in its own neighbour table.
        observations.AddRange(OwnInterfaces(subnet));

        var confirmed = observations.Count(o => o.IsPresent);
        LogScanned(logger, confirmed, settings.ScanSubnet);
        return observations;
    }

    private static async Task ProbeAsync(IPNetwork subnet, CancellationToken cancellationToken)
    {
        using var udp = new UdpClient(AddressFamily.InterNetwork);
        foreach (var host in Ipv4Subnet.Hosts(subnet))
        {
            try
            {
                // Port 9 is the "discard" port; the content does not matter, only the ARP lookup it causes.
                await udp.SendAsync(ProbePayload, new IPEndPoint(host, 9), cancellationToken);
            }
            catch (SocketException)
            {
                // Unreachable addresses are expected while probing.
            }
        }
    }

    private static async Task<string> ReadNeighborTableAsync(CancellationToken cancellationToken)
    {
        var start = new ProcessStartInfo("ip") { RedirectStandardOutput = true, UseShellExecute = false };
        foreach (var argument in new[] { "-4", "-j", "neigh", "show" })
        {
            start.ArgumentList.Add(argument);
        }

        using var process = Process.Start(start) ?? throw new InvalidOperationException("Could not start 'ip'.");
        var output = await process.StandardOutput.ReadToEndAsync(cancellationToken);
        await process.WaitForExitAsync(cancellationToken);
        return output;
    }

    /// <summary>
    /// .NET reports Wi-Fi cards on Linux as Ethernet, so the kernel decides: only wireless
    /// interfaces have a "wireless" folder. The Wi-Fi band stays Unknown here; the router knows it.
    /// </summary>
    private static ConnectionType OwnConnectionType(NetworkInterface nic)
    {
        if (nic.NetworkInterfaceType == NetworkInterfaceType.Wireless80211
            || Directory.Exists(Path.Combine("/sys/class/net", nic.Name, "wireless")))
        {
            return ConnectionType.Unknown;
        }

        return nic.NetworkInterfaceType == NetworkInterfaceType.Ethernet ? ConnectionType.Ethernet : ConnectionType.Unknown;
    }

    private static IEnumerable<NetworkObservation> OwnInterfaces(IPNetwork subnet)
    {
        foreach (var nic in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (nic.OperationalStatus != OperationalStatus.Up || !MacAddress.TryParse(nic.GetPhysicalAddress().ToString(), out var mac))
            {
                continue;
            }

            var address = nic.GetIPProperties().UnicastAddresses
                .Select(u => u.Address)
                .FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork && subnet.Contains(a));
            if (address is null)
            {
                continue;
            }

            yield return new NetworkObservation(mac, ObservationSource.NetworkScan)
            {
                IpAddress = address,
                Name = Environment.MachineName,
                Connection = OwnConnectionType(nic),
                IsPresent = true,
            };
        }
    }

    [LoggerMessage(Level = LogLevel.Debug, Message = "Network scan confirmed {Count} devices in {Subnet}")]
    private static partial void LogScanned(ILogger logger, int count, string subnet);
}
