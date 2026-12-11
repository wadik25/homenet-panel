using System.Globalization;

namespace HomeNet.Domain.Devices;

/// <summary>
/// A hardware (MAC) address, normalised to lowercase "aa:bb:cc:dd:ee:ff".
/// It is the identity of a device: IP addresses change, the MAC usually does not.
/// </summary>
public readonly record struct MacAddress : IComparable<MacAddress>
{
    private readonly byte[]? _bytes;

    private MacAddress(byte[] bytes) => _bytes = bytes;

    public ReadOnlySpan<byte> Bytes => _bytes;

    public byte[] ToByteArray() => Bytes.ToArray();

    /// <summary>
    /// Set when the address was not assigned by the manufacturer. Phones and laptops use such
    /// random ("private") addresses per Wi-Fi network, so they can change over time.
    /// </summary>
    public bool IsLocallyAdministered => _bytes is not null && (_bytes[0] & 0x02) != 0;

    /// <summary>First three bytes, the manufacturer prefix (OUI). Meaningless for private addresses.</summary>
    public string Oui => ToString()[..8];

    public static MacAddress Parse(string input) =>
        TryParse(input, out var mac) ? mac : throw new FormatException($"'{input}' is not a valid MAC address.");

    /// <summary>Accepts "aa:bb:cc:dd:ee:ff", "AA-BB-CC-DD-EE-FF", "aabb.ccdd.eeff" and "aabbccddeeff".</summary>
    public static bool TryParse(string? input, out MacAddress mac)
    {
        mac = default;
        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        Span<char> hex = stackalloc char[12];
        var count = 0;
        foreach (var c in input.Trim())
        {
            if (c is ':' or '-' or '.')
            {
                continue;
            }

            if (!char.IsAsciiHexDigit(c) || count == 12)
            {
                return false;
            }

            hex[count++] = c;
        }

        if (count != 12)
        {
            return false;
        }

        var bytes = new byte[6];
        for (var i = 0; i < 6; i++)
        {
            bytes[i] = byte.Parse(hex.Slice(i * 2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        }

        // 00:00:00:00:00:00 shows up for incomplete neighbour entries and is never a real device.
        if (bytes.All(b => b == 0))
        {
            return false;
        }

        mac = new MacAddress(bytes);
        return true;
    }

    public static MacAddress FromBytes(ReadOnlySpan<byte> bytes) =>
        bytes.Length == 6 ? new MacAddress(bytes.ToArray()) : throw new ArgumentException("A MAC address has 6 bytes.", nameof(bytes));

    public bool Equals(MacAddress other) => Bytes.SequenceEqual(other.Bytes);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.AddBytes(Bytes);
        return hash.ToHashCode();
    }

    public int CompareTo(MacAddress other) => Bytes.SequenceCompareTo(other.Bytes);

    public static bool operator <(MacAddress left, MacAddress right) => left.CompareTo(right) < 0;

    public static bool operator >(MacAddress left, MacAddress right) => left.CompareTo(right) > 0;

    public static bool operator <=(MacAddress left, MacAddress right) => left.CompareTo(right) <= 0;

    public static bool operator >=(MacAddress left, MacAddress right) => left.CompareTo(right) >= 0;

    public override string ToString() =>
        _bytes is null ? string.Empty : string.Join(':', _bytes.Select(b => b.ToString("x2", CultureInfo.InvariantCulture)));
}
