using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Tellurian.Trains.Planning.App.Tests;

/// <summary>A layout drawing read on the Import tab: which station tracks are left to link in Module Draw.</summary>
[TestClass]
public sealed class DrawnTracksUiTests : PlaywrightTestBase
{
    [TestMethod]
    public async Task Tracks_left_to_link_are_listed_by_location()
    {
        await Page.GotoAppAsync("/import", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await Page.SetInputFilesAsync("input[type=file]", Directory.GetFiles("TestData", "Grimsl*.layoutdrawing.json").Single());

        var list = Page.Locator(".drawn-tracks");
        await Expect(list).ToContainTextAsync("Tracks to link in the layout drawing");
        await list.Locator("summary").ClickAsync();
        await Expect(list.Locator("tr").Filter(new() { HasText = "Jästbolaget" })).ToContainTextAsync("No tracks are drawn.");
        await Page.ScreenshotAsync(new PageScreenshotOptions { Path = ScreenshotPath("drawn-tracks.png"), FullPage = true });
    }
}
