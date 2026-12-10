using Microsoft.Playwright;

namespace Tellurian.Trains.Planning.App.Tests;

/// <summary>Diagnostic capture of the app's browser console + uncaught errors at startup.</summary>
[TestClass]
public sealed class StartupDiagnostics : PlaywrightTestBase
{
    public TestContext TestContext { get; set; } = default!;

    [TestMethod]
    public async Task Capture_startup_console()
    {
        var lines = new List<string>();
        Page.Console += (_, m) => lines.Add($"[{m.Type}] {m.Text}");
        Page.PageError += (_, e) => lines.Add($"[pageerror] {e}");

        await Page.GotoAppAsync("/", new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
        await Page.WaitForTimeoutAsync(4000);

        await File.WriteAllLinesAsync(ScreenshotPath("startup-console.txt"), lines, TestContext.CancellationToken);
        await Page.ScreenshotAsync(new PageScreenshotOptions { Path = ScreenshotPath("startup.png"), FullPage = true });
    }
}
