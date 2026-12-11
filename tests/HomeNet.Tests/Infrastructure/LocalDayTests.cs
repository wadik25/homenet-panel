using HomeNet.Infrastructure.Panel;

namespace HomeNet.Tests.Infrastructure;

public class LocalDayTests
{
    private static readonly TimeZoneInfo Berlin = TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin");

    [Fact]
    public void Today_starts_at_local_midnight_in_winter()
    {
        // 00:30 local time in Berlin (UTC+1) is still 23:30 of the previous day in UTC.
        var now = new DateTimeOffset(2026, 12, 10, 23, 30, 0, TimeSpan.Zero);

        var start = PanelQueries.StartOfLocalDay(now, Berlin);

        Assert.Equal(new DateTimeOffset(2026, 12, 10, 23, 0, 0, TimeSpan.Zero), start.ToUniversalTime());
    }

    [Fact]
    public void Today_starts_at_local_midnight_in_summer()
    {
        var now = new DateTimeOffset(2026, 7, 1, 12, 0, 0, TimeSpan.Zero);

        var start = PanelQueries.StartOfLocalDay(now, Berlin);

        Assert.Equal(new DateTimeOffset(2026, 6, 30, 22, 0, 0, TimeSpan.Zero), start.ToUniversalTime());
    }
}
