using HomeNet.Infrastructure.Configuration;

namespace HomeNet.Tests.Infrastructure;

public class DotEnvTests
{
    [Fact]
    public void Parses_keys_values_quotes_and_skips_comments()
    {
        var values = DotEnv.Parse(
        [
            "# comment",
            "",
            "POSTGRES_DB=homenet",
            "export POSTGRES_USER = homenet ",
            "POSTGRES_PASSWORD=\"with spaces=and equals\"",
            "INVALID_LINE",
        ]).ToDictionary();

        Assert.Equal(3, values.Count);
        Assert.Equal("homenet", values["POSTGRES_DB"]);
        Assert.Equal("homenet", values["POSTGRES_USER"]);
        Assert.Equal("with spaces=and equals", values["POSTGRES_PASSWORD"]);
    }
}
