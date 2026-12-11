namespace HomeNet.Web.Presentation;

/// <summary>
/// One identify dialog lives in the layout; pages ask for it through this service
/// (scoped, so one per browser tab).
/// </summary>
public sealed class IdentifyDialogService
{
    public event Func<Guid, Task>? OpenRequested;

    public Task OpenAsync(Guid deviceId) => OpenRequested?.Invoke(deviceId) ?? Task.CompletedTask;
}
