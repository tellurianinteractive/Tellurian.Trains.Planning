using System.Diagnostics;
using Microsoft.Playwright;

namespace Tellurian.Trains.Planning.App.Tests;

/// <summary>
/// Assembly-wide fixture: ensures the Planning.App is running and a headless browser is available.
/// Set the environment variable <c>PLANNING_APP_BASEURL</c> to point the tests at an already-running
/// server (e.g. one launched by the run-skill); otherwise the fixture launches it with
/// <c>dotnet run --launch-profile http</c> and stops it on cleanup.
/// </summary>
[TestClass]
public static class AppFixture
{
    private static Process? _appProcess;
    private static IPlaywright? _playwright;

    private static readonly Uri DefaultBaseUri = new("http://localhost:5097");

    /// <summary>The base address the tests navigate to.</summary>
    public static Uri BaseUri { get; private set; } = DefaultBaseUri;

    /// <summary>The shared headless browser; each test creates its own isolated context.</summary>
    public static IBrowser Browser { get; private set; } = default!;

    [AssemblyInitialize]
    public static async Task AssemblyInitialize(TestContext context)
    {
        var configured = Environment.GetEnvironmentVariable("PLANNING_APP_BASEURL");
        if (!string.IsNullOrWhiteSpace(configured))
        {
            BaseUri = new Uri(configured.TrimEnd('/'));
        }
        else
        {
            BaseUri = DefaultBaseUri;
            _appProcess = StartApp();
        }

        await WaitForServerAsync(BaseUri, TimeSpan.FromMinutes(2), context.CancellationToken);

        // A backstop for the page loads the app starts itself, such as the reload after choosing a language,
        // which PageNavigation cannot wait for: the app may take a few seconds to start again.
        Assertions.SetDefaultExpectTimeout(10_000);

        _playwright = await Playwright.CreateAsync();
        Browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
    }

    [AssemblyCleanup]
    public static async Task AssemblyCleanup()
    {
        if (Browser is not null) await Browser.DisposeAsync();
        _playwright?.Dispose();
        if (_appProcess is { HasExited: false })
        {
            // Best effort: the app may exit by itself between the check and the kill.
            try { _appProcess.Kill(entireProcessTree: true); }
            catch (InvalidOperationException) { }
            catch (System.ComponentModel.Win32Exception) { }
        }
    }

    private static Process StartApp()
    {
        var appProject = Path.Combine(FindRepoRoot(), "Planning.App");
        var psi = new ProcessStartInfo("dotnet", $"run --project \"{appProject}\" --launch-profile http")
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        var process = Process.Start(psi)
            ?? throw new InvalidOperationException("Failed to start Planning.App.");
        // Drain output so the child process does not block on a full pipe.
        process.OutputDataReceived += (_, _) => { };
        process.ErrorDataReceived += (_, _) => { };
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();
        return process;
    }

    private static async Task WaitForServerAsync(Uri baseUri, TimeSpan timeout, CancellationToken cancellationToken)
    {
        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
        var waited = Stopwatch.StartNew();
        while (waited.Elapsed < timeout)
        {
            try
            {
                using var response = await http.GetAsync(baseUri, cancellationToken);
                if (response.IsSuccessStatusCode) return;
            }
            catch (HttpRequestException)
            {
                // Server not accepting connections yet.
            }
            catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                // The request timed out: the server is still starting.
            }
            await Task.Delay(1000, cancellationToken);
        }
        throw new TimeoutException($"Planning.App did not become ready at {baseUri} within {timeout}.");
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !dir.EnumerateFiles("*.slnx").Any())
            dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("Could not locate the repository root (no .slnx found).");
    }
}
