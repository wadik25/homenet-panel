using HomeNet.Domain.Devices;

namespace HomeNet.Domain.People;

public sealed class Person
{
    private readonly List<Device> _devices = [];

    private Person()
    {
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public IReadOnlyCollection<Device> Devices => _devices;

    /// <summary>Longest name a person can have.</summary>
    public const int MaxNameLength = 60;

    public static Person Create(string name) => new() { Id = Guid.CreateVersion7(), Name = Validate(name) };

    public void Rename(string name) => Name = Validate(name);

    private static string Validate(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var trimmed = name.Trim();
        if (trimmed.Length > MaxNameLength)
        {
            throw new ArgumentException($"A name has at most {MaxNameLength} characters.", nameof(name));
        }

        return trimmed;
    }
}
