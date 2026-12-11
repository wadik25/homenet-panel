namespace HomeNet.Domain.Observations;

/// <summary>A place the panel learns about devices from: its own network scan, a router, ...</summary>
public interface IDeviceSource
{
    string Name { get; }

    Task<IReadOnlyList<NetworkObservation>> ObserveAsync(CancellationToken cancellationToken);
}
