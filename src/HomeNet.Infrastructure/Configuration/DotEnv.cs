namespace HomeNet.Infrastructure.Configuration;

/// <summary>
/// Reads a .env file (KEY=VALUE per line) into environment variables, so local secrets stay
/// out of appsettings.json and out of Git. Variables that already exist are not overwritten.
/// </summary>
public static class DotEnv
{
    public static string? Load(string? startDirectory = null)
    {
        var file = Find(startDirectory ?? Directory.GetCurrentDirectory());
        if (file is null)
        {
            return null;
        }

        foreach (var (key, value) in Parse(File.ReadLines(file)))
        {
            if (Environment.GetEnvironmentVariable(key) is null)
            {
                Environment.SetEnvironmentVariable(key, value);
            }
        }

        return file;
    }

    public static IEnumerable<KeyValuePair<string, string>> Parse(IEnumerable<string> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);

        foreach (var raw in lines)
        {
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith('#'))
            {
                continue;
            }

            if (line.StartsWith("export ", StringComparison.Ordinal))
            {
                line = line["export ".Length..].TrimStart();
            }

            var separator = line.IndexOf('=', StringComparison.Ordinal);
            if (separator <= 0)
            {
                continue;
            }

            var key = line[..separator].Trim();
            var value = line[(separator + 1)..].Trim();
            if (value.Length >= 2 && (value[0] is '"' or '\'') && value[^1] == value[0])
            {
                value = value[1..^1];
            }

            yield return new(key, value);
        }
    }

    private static string? Find(string directory)
    {
        for (var dir = new DirectoryInfo(directory); dir is not null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, ".env");
            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        return null;
    }
}
