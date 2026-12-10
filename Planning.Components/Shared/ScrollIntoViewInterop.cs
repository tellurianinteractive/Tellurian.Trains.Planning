using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Tellurian.Trains.Planning.Components.Shared;

/// <summary>
/// Scrolls an element inside a component into view, such as the row or graph lines of the selected train.
/// Owns the JavaScript module, so a component creates one and disposes it with itself.
/// </summary>
internal sealed class ScrollIntoViewInterop(IJSRuntime js) : IAsyncDisposable
{
    internal const string ModulePath = "./_content/Tellurian.Trains.Planning.Components/js/scroll.js";
    internal const string ScrollIntoViewMethod = "scrollIntoView";

    private IJSObjectReference? _module;

    /// <summary>
    /// Scrolls the first element inside <paramref name="root"/> matching <paramref name="selector"/> into view.
    /// </summary>
    /// <param name="root">The element to search within.</param>
    /// <param name="selector">A CSS selector.</param>
    /// <param name="alignment">Where the element should end up along the block axis.</param>
    /// <param name="cancellationToken">Cancels the call.</param>
    public async ValueTask ScrollIntoViewAsync(ElementReference root, string selector, ScrollAlignment alignment, CancellationToken cancellationToken = default)
    {
        _module ??= await js.InvokeAsync<IJSObjectReference>("import", cancellationToken, ModulePath);
        await _module.InvokeVoidAsync(ScrollIntoViewMethod, cancellationToken, root, selector, alignment.BlockValue());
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
