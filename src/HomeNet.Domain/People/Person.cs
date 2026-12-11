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

    public static Person Create(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return new Person { Id = Guid.CreateVersion7(), Name = name.Trim() };
    }
}
