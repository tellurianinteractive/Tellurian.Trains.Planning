using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Tellurian.Trains.Planning.Components.Scheduling;

/// <summary>
/// The browser side of dragging a time handle: captures the pointer and reports its movement in the graph's own
/// units, and the keys pressed while dragging, to a <see cref="TimeHandleLayer"/>. Owns the JavaScript module.
/// </summary>
internal sealed class TimeHandleDragInterop(IJSRuntime js) : IAsyncDisposable
{
    internal const string ModulePath = "./_content/Tellurian.Trains.Planning.Components/js/time-handles.js";
    internal const string StartDragMethod = "startDrag";
    internal const string StopDragMethod = "stopDrag";

    private IJSObjectReference? _module;

    /// <summary>
    /// Starts following the pointer that went down on a handle inside <paramref name="layer"/>. Every report about
    /// the drag carries <paramref name="token"/>, so reports about a drag that has been replaced can be ignored.
    /// </summary>
    public async ValueTask StartDragAsync(ElementReference layer, DotNetObjectReference<TimeHandleLayer> receiver, int token, long pointerId, double clientX, double clientY, CancellationToken cancellationToken = default)
    {
        _module ??= await js.InvokeAsync<IJSObjectReference>("import", cancellationToken, ModulePath);
        await _module.InvokeVoidAsync(StartDragMethod, cancellationToken, layer, receiver, token, pointerId, clientX, clientY);
    }

    /// <summary>Stops following the pointer, such as when the drag is cancelled with Esc.</summary>
    public async ValueTask StopDragAsync(CancellationToken cancellationToken = default)
    {
        if (_module is not null) await _module.InvokeVoidAsync(StopDragMethod, cancellationToken);
    }

    /// <inheritdoc/>
    public async ValueTask DisposeAsync()
    {
        try
        {
            if (_module is not null)
            {
                await _module.InvokeVoidAsync(StopDragMethod);
                await _module.DisposeAsync();
            }
        }
        catch (JSDisconnectedException)
        {
            // The browser has gone; there is nothing left to release.
        }
    }
}
