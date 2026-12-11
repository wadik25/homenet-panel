using HomeNet.Infrastructure.Collection;
using Microsoft.AspNetCore.Components;

namespace HomeNet.Web.Components.Ui;

/// <summary>
/// A page that reloads whenever the collector finished a run or the owner changed something
/// (in this tab or another one). No polling: the server pushes the new render over the circuit.
/// </summary>
public abstract class LivePage : ComponentBase, IDisposable
{
    [Inject] private CollectionSignal Signal { get; set; } = default!;

    [Inject] protected TimeProvider Time { get; set; } = default!;

    protected DateTimeOffset Now { get; private set; }

    protected override async Task OnInitializedAsync()
    {
        Signal.Changed += OnSignal;
        Now = Time.GetUtcNow();
        await LoadAsync();
    }

    protected abstract Task LoadAsync();

    protected async Task ReloadAsync()
    {
        Now = Time.GetUtcNow();
        await LoadAsync();
        StateHasChanged();
    }

    private void OnSignal() => _ = InvokeAsync(ReloadAsync);

    public void Dispose()
    {
        Signal.Changed -= OnSignal;
        GC.SuppressFinalize(this);
    }
}
