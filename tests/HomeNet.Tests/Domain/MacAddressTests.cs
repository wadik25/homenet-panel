using HomeNet.Domain.Devices;

namespace HomeNet.Tests.Domain;

public class MacAddressTests
{
    [Theory]
    [InlineData("A8:A1:59:3E:10:72")]
    [InlineData("a8-a1-59-3e-10-72")]
    [InlineData("a8a1.593e.1072")]
    [InlineData("a8a1593e1072")]
    public void Parse_accepts_common_notations_and_normalises(string input)
    {
        Assert.Equal("a8:a1:59:3e:10:72", MacAddress.Parse(input).ToString());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("a8:a1:59:3e:10")]
    [InlineData("a8:a1:59:3e:10:72:00")]
    [InlineData("zz:a1:59:3e:10:72")]
    [InlineData("00:00:00:00:00:00")]
    public void TryParse_rejects_invalid_input(string? input)
    {
        Assert.False(MacAddress.TryParse(input, out _));
    }

    [Fact]
    public void Same_address_in_different_notation_is_equal()
    {
        Assert.Equal(MacAddress.Parse("A8-A1-59-3E-10-72"), MacAddress.Parse("a8:a1:59:3e:10:72"));
    }

    [Theory]
    [InlineData("6a:3f:91:2c:d4:c1", true)]  // second hex digit 2, 6, a or e: private
    [InlineData("d2:81:7a:c4:3b:5e", true)]
    [InlineData("a8:a1:59:3e:10:72", false)] // manufacturer address
    public void Detects_private_addresses(string input, bool expected)
    {
        Assert.Equal(expected, MacAddress.Parse(input).IsLocallyAdministered);
    }
}
