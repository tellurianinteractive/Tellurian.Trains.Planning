using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Tellurian.Trains.Planning.Components.Scheduling;

/// <summary>
/// The browser side of dragging in the graphical timetable, a time handle (<see cref="TimeHandleLayer"/>) or the
/// selected train's line (<see cref="TrainMoveLayer"/>): captures the pointer and reports its movement in the graph's
/// own units, and the keys pressed while dragging, to the receiver. Owns the JavaScript module.
/// </summary>
internal sealed class GraphDragInterop(IJSRuntime js) : IAsyncDisposable
{
    internal const string ModulePath = "./_content/Tellurian.Trains.Planning.Components/js/graph-drag.js";
    internal const string StartDragMethod = "startDrag";
    internal const string StopDragMethod = "stopDrag";

    private static int _lastToken;

    private IJSObjectReference? _module;

    // The token of the latest drag this interop started, so disposing it stops only that drag.
    private int _ownToken;

    /// <summary>
    /// A token for a new drag, never the same as that of another drag in this window, whichever layer starts it: the
    /// script keeps one drag at a time, and a layer can then only stop its own (<see cref="StopDragAsync"/>).
    /// </summary>
    public static int NextToken() => Interlocked.Increment(ref _lastToken);

    /// <summary>
    /// Starts following the pointer that went down inside <paramref name="layer"/>. Every report about the drag
    /// carries <paramref name="token"/>, so reports about a drag that has been replaced can be ignored. With a
    /// <paramref name="threshold"/>, the drag only begins once the pointer has moved that far along the time axis, so
    /// a plain click is left alone; a release before that is reported as a cancelled drag.
    /// </summary>
    /// <returns>Where the pointer went down, in the graph's own units.</returns>
    public async ValueTask<Offset> StartDragAsync<TReceiver>(ElementReference layer, DotNetObjectReference<TReceiver> receiver, int token, long pointerId, double clientX, double clientY, double threshold = 0, TimeAxisDirection axis = TimeAxisDirection.Horisontal, CancellationToken cancellationToken = default)
        where TReceiver : class
    {
        _module ??= await js.InvokeAsync<IJSObjectReference>("import", cancellationToken, ModulePath);
        _ownToken = token;
        var origin = await _module.InvokeAsync<double[]?>(StartDragMethod, cancellationToken, layer, receiver, token, pointerId, clientX, clientY, threshold, AxisName(axis));
        return origin is [var x, var y] ? new Offset((int)Math.Round(x), (int)Math.Round(y)) : default;
    }

    /// <summary>
    /// Stops following the pointer of the drag with <paramref name="token"/>, such as when it is cancelled with Esc. A
    /// drag another layer has started since is left alone.
    /// </summary>
    public async ValueTask StopDragAsync(int token, CancellationToken cancellationToken = default)
    {
        if (_module is not null) await _module.InvokeVoidAsync(StopDragMethod, cancellationToken, token);
    }

    private static string AxisName(TimeAxisDirection axis) => axis == TimeAxisDirection.Vertical ? "vertical" : "horizontal";

    /// <inheritdoc/>
    public async ValueTask DisposeAsync()
    {
        try
        {
            if (_module is not null)
            {
                await _module.InvokeVoidAsync(StopDragMethod, _ownToken);
                await _module.DisposeAsync();
            }
        }
        catch (JSDisconnectedException)
        {
            // The browser has gone; there is nothing left to release.
        }
    }
}
