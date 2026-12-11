using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;

namespace HomeNet.Infrastructure.Scanning;

public static class Ipv4Subnet
{
    /// <summary>Largest network the scan accepts (/22 = 1022 hosts), so a typo can't start a huge scan.</summary>
    public const int SmallestPrefix = 22;

    public static IPNetwork Parse(string cidr)
    {
        var network = IPNetwork.Parse(cidr);
        if (network.BaseAddress.AddressFamily != AddressFamily.InterNetwork)
        {
            throw new ArgumentException($"'{cidr}' is not an IPv4 subnet.", nameof(cidr));
        }

        if (network.PrefixLength is < SmallestPrefix or > 30)
        {
            throw new ArgumentException($"Subnet '{cidr}' must have a prefix between /{SmallestPrefix} and /30.", nameof(cidr));
        }

        return network;
    }

    /// <summary>All usable host addresses, without the network and broadcast address.</summary>
    public static IEnumerable<IPAddress> Hosts(IPNetwork network)
    {
        var first = BinaryPrimitives.ReadUInt32BigEndian(network.BaseAddress.GetAddressBytes());
        var size = 1u << (32 - network.PrefixLength);
        var bytes = new byte[4];
        for (var offset = 1u; offset < size - 1; offset++)
        {
            BinaryPrimitives.WriteUInt32BigEndian(bytes, first + offset);
            yield return new IPAddress(bytes);
        }
    }
}
