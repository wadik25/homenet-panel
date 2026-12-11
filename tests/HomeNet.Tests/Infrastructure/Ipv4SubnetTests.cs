using System.Net;
using HomeNet.Infrastructure.Scanning;

namespace HomeNet.Tests.Infrastructure;

public class Ipv4SubnetTests
{
    [Fact]
    public void A_slash_24_has_254_hosts_without_network_and_broadcast()
    {
        var hosts = Ipv4Subnet.Hosts(Ipv4Subnet.Parse("192.168.1.0/24")).ToList();

        Assert.Equal(254, hosts.Count);
        Assert.Equal(IPAddress.Parse("192.168.1.1"), hosts[0]);
        Assert.Equal(IPAddress.Parse("192.168.1.254"), hosts[^1]);
    }

    [Theory]
    [InlineData("10.0.0.0/8")]
    [InlineData("fe80::/64")]
    public void Rejects_subnets_that_are_too_large_or_not_ipv4(string cidr)
    {
        Assert.Throws<ArgumentException>(() => Ipv4Subnet.Parse(cidr));
    }
}
