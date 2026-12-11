namespace HomeNet.Infrastructure.Configuration;

public sealed class HomeNetOptions
{
    /// <summary>Local gRPC address of the Starlink router, e.g. "192.168.1.1:9000". Empty disables it.</summary>
    public string StarlinkRouterAddress { get; set; } = "192.168.1.1:9000";

    /// <summary>Subnet the network scan covers, e.g. "192.168.1.0/24".</summary>
    public string ScanSubnet { get; set; } = "192.168.1.0/24";

    public TimeSpan ScanInterval { get; set; } = TimeSpan.FromSeconds(60);

    /// <summary>
    /// Wait after probing the subnet before reading the neighbour table. Linux re-checks an
    /// entry about 5 s after it was used and marks it REACHABLE or FAILED shortly after.
    /// </summary>
    public TimeSpan NeighborSettleTime { get; set; } = TimeSpan.FromSeconds(8);
}
