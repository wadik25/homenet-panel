using HomeNet.Domain.Usage;

namespace HomeNet.Tests.Domain;

public class UsageCalculatorTests
{
    [Fact]
    public void First_reading_counts_nothing_because_there_is_no_baseline()
    {
        var delta = UsageCalculator.Between(null, new ByteCounters(Downloaded: 80_000, Uploaded: 5_000));

        Assert.True(delta.IsEmpty);
    }

    [Fact]
    public void Counts_the_difference_between_two_readings()
    {
        var delta = UsageCalculator.Between(new ByteCounters(10_000, 1_000), new ByteCounters(30_000, 1_500));

        Assert.Equal(20_000, delta.DownloadBytes);
        Assert.Equal(500, delta.UploadBytes);
    }

    [Fact]
    public void Smaller_counter_means_reconnect_and_counts_the_new_value()
    {
        var delta = UsageCalculator.Between(new ByteCounters(5_000_000, 900_000), new ByteCounters(40_000, 2_000));

        Assert.Equal(40_000, delta.DownloadBytes);
        Assert.Equal(2_000, delta.UploadBytes);
    }

    [Fact]
    public void Hour_of_cuts_to_the_full_utc_hour()
    {
        var at = new DateTimeOffset(2026, 12, 8, 22, 47, 13, TimeSpan.FromHours(1));

        Assert.Equal(new DateTimeOffset(2026, 12, 8, 21, 0, 0, TimeSpan.Zero), UsageHour.HourOf(at));
    }
}
