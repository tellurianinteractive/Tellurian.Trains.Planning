using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Tellurian.Trains.Planning.Components.Scheduling;

/// <summary>
/// The browser side of the menu of a train (<see cref="TrainContextMenu"/>): places it, moves the focus between its
/// items with the arrow keys and gives the focus back to the graph when it goes. Owns the JavaScript module.
/// </summary>
internal sealed class TrainMenuInterop(IJSRuntime js) : IAsyncDisposable
{
    internal const string ModulePath = "./_content/Tellurian.Trains.Planning.Components/js/train-menu.js";
    internal const string ShowMethod = "show";
    internal const string RestoreFocusMethod = "restoreFocus";

    private IJSObjectReference? _module;

    /// <summary>
    /// Places the menu at (<paramref name="clientX"/>, <paramref name="clientY"/>), or, without them, at the first
    /// element inside <paramref name="root"/> matching <paramref name="selector"/>, keeps it inside the window and
    /// focuses its first item.
    /// </summary>
    public async ValueTask ShowAsync(ElementReference menu, double? clientX, double? clientY, ElementReference? root, string selector, CancellationToken cancellationToken = default)
    {
        _module ??= await js.InvokeAsync<IJSObjectReference>("import", cancellationToken, ModulePath);
        await _module.InvokeVoidAsync(ShowMethod, cancellationToken, menu, clientX, clientY, root, selector);
    }

    /// <summary>
    /// Gives the focus back to the graph the menu was asked for in, or to the graph toolbar when that graph has gone,
    /// unless the focus has already moved on, such as to a dialog the chosen item opened.
    /// </summary>
    public async ValueTask RestoreFocusAsync(CancellationToken cancellationToken = default)
    {
        if (_module is not null) await _module.InvokeVoidAsync(RestoreFocusMethod, cancellationToken);
    }

    /// <inheritdoc/>
    public async ValueTask DisposeAsync()
    {
        try
        {
            if (_module is not null) await _module.DisposeAsync();
        }
        catch (JSDisconnectedException)
        {
            // The browser has gone; there is nothing left to release.
        }
    }
}
