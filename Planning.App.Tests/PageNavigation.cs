using Microsoft.Playwright;

namespace Tellurian.Trains.Planning.App.Tests;

/// <summary>
/// Navigation that waits for the app to have started before the test goes on.
/// </summary>
/// <remarks>
/// Every page load starts the Blazor WebAssembly app from scratch, and the Debug build the tests run against
/// interprets every assembly, so starting can take well over the 5 seconds an assertion waits — above all on
/// a machine busy with other work. Waiting for the start separately, with time to spare, lets every assertion
/// afterwards keep its short timeout and fail quickly where something is really wrong.
/// </remarks>
public static class PageNavigation
{
    /// <summary>How long the app may take to start after a page load.</summary>
    public static readonly TimeSpan StartTimeout = TimeSpan.FromSeconds(30);

    /// <summary>Navigates to <paramref name="path"/>, relative to the app's base address, and waits until the app has started.</summary>
    public static async Task<IResponse?> GotoAppAsync(this IPage page, string path, PageGotoOptions? options = null)
    {
        var response = await page.GotoAsync(path, options);
        await page.WaitForAppAsync();
        return response;
    }

    /// <summary>Reloads the page and waits until the app has started.</summary>
    public static async Task<IResponse?> ReloadAppAsync(this IPage page, PageReloadOptions? options = null)
    {
        var response = await page.ReloadAsync(options);
        await page.WaitForAppAsync();
        return response;
    }

    /// <summary>
    /// Waits until the app has rendered for the first time: the host page shows a loading indicator inside
    /// <c>#app</c>, and the app replaces it with its own content when it starts.
    /// </summary>
    public static async Task WaitForAppAsync(this IPage page) =>
        await page.WaitForFunctionAsync(
            "() => { const app = document.querySelector('#app'); return app !== null && app.querySelector('.loading-progress') === null; }",
            null,
            new PageWaitForFunctionOptions { Timeout = (float)StartTimeout.TotalMilliseconds, PollingInterval = 100 });
}
