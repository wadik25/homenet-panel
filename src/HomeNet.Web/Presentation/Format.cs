using System.Globalization;

namespace HomeNet.Web.Presentation;

/// <summary>German formatting for numbers, data volumes and times shown in the panel.</summary>
public static class Format
{
    public static readonly CultureInfo German = CultureInfo.GetCultureInfo("de-DE");

    /// <summary>Keeps number and unit on one line.</summary>
    private const char Nbsp = ' ';

    /// <summary>Decimal units like the router (1 MB = 1,000,000 bytes).</summary>
    public static string Bytes(long bytes) => bytes switch
    {
        <= 0 => $"0{Nbsp}MB",
        < 1_000 => $"{bytes}{Nbsp}B",
        < 1_000_000 => $"{(bytes / 1e3).ToString("0", German)}{Nbsp}KB",
        < 10_000_000 => $"{(bytes / 1e6).ToString("0.0", German)}{Nbsp}MB",
        < 1_000_000_000 => $"{(bytes / 1e6).ToString("0", German)}{Nbsp}MB",
        < 10_000_000_000 => $"{(bytes / 1e9).ToString("0.00", German)}{Nbsp}GB",
        _ => $"{(bytes / 1e9).ToString("0.0", German)}{Nbsp}GB",
    };

    /// <summary>Like <see cref="Bytes"/>, but a dash for nothing, so empty cells stay quiet.</summary>
    public static string BytesOrDash(long bytes) => bytes > 0 ? Bytes(bytes) : "–";

    public static DateTimeOffset Local(DateTimeOffset at) => TimeZoneInfo.ConvertTime(at, TimeZoneInfo.Local);

    public static string Clock(DateTimeOffset at) => Local(at).ToString("HH:mm", German);

    /// <summary>"21:47", "gestern, 21:47" or "08.12., 21:47".</summary>
    public static string When(DateTimeOffset at, DateTimeOffset now)
    {
        var local = Local(at);
        var today = Local(now).Date;
        if (local.Date == today)
        {
            return local.ToString("HH:mm", German);
        }

        return local.Date == today.AddDays(-1)
            ? $"gestern, {local.ToString("HH:mm", German)}"
            : local.ToString("dd.MM., HH:mm", German);
    }

    /// <summary>"jetzt", "vor 4 min", "vor 3 h", otherwise the date.</summary>
    public static string Ago(DateTimeOffset at, DateTimeOffset now)
    {
        var age = now - at;
        if (age < TimeSpan.FromSeconds(90))
        {
            return "jetzt";
        }

        if (age < TimeSpan.FromHours(1))
        {
            return $"vor {(int)age.TotalMinutes}{Nbsp}min";
        }

        return age < TimeSpan.FromHours(12) ? $"vor {(int)age.TotalHours}{Nbsp}h" : When(at, now);
    }

    public static string Seconds(TimeSpan age) => age.TotalSeconds < 1 ? "0" : ((int)age.TotalSeconds).ToString(German);

    /// <summary>"Dienstag, 8. Dezember, 22:14".</summary>
    public static string LongDate(DateTimeOffset now) => Local(now).ToString("dddd, d. MMMM, HH:mm", German);

    public static string Count(int value, string one, string many) => value == 1 ? $"1 {one}" : $"{value.ToString(German)} {many}";

    public static string Number(int value) => value.ToString(German);
}
