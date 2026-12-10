using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace Tellurian.Trains.Planning.App.Tests;

/// <summary>
/// End-to-end cover for a signature shared by two operation locations: the form refuses one already in
/// use, and a plan stored with a shared signature still opens on the Operation Locations tab.
/// </summary>
[TestClass]
public sealed class DuplicateSignatureUiTests : PlaywrightTestBase
{
    private const string StorageKey = "planning.schedule.v2";
    private static PageGotoOptions Idle => new() { WaitUntil = WaitUntilState.NetworkIdle };

    [TestMethod]
    public async Task A_signature_in_use_is_refused_when_editing()
    {
        var pageErrors = new List<string>();
        Page.PageError += (_, error) => pageErrors.Add(error);
        await CreateTwoLocations();

        await Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Edit" }).Last.ClickAsync();
        var signature = Field("Signature").Locator("input");
        await signature.FillAsync("G");
        await signature.BlurAsync();

        await Expect(Field("Signature").Locator(".error")).ToContainTextAsync("The signature must be unique");
        await Expect(Field("Signature").Locator("input")).ToHaveValueAsync("Bru");
        Assert.IsEmpty(pageErrors, $"Uncaught JS errors: {string.Join(" | ", pageErrors)}");
    }

    [TestMethod]
    public async Task A_plan_stored_with_a_shared_signature_still_lists_its_locations()
    {
        var pageErrors = new List<string>();
        Page.PageError += (_, error) => pageErrors.Add(error);
        await CreateTwoLocations();
        var stored = await WaitForStored("\"Bru\"");

        // A plan saved before signatures were checked on edit: both locations signed "G".
        await Page.EvaluateAsync("""
            async ([key, json]) => {
                const module = await import('/_content/Tellurian.Trains.Planning.Components/js/storage.js');
                await module.set(key, json);
            }
            """, new[] { StorageKey, stored.Replace("\"Bru\"", "\"G\"", StringComparison.Ordinal) });
        await Page.GotoAppAsync("/operation-locations", Idle);

        await Expect(Page.Locator("table")).ToContainTextAsync("Bruket");
        await Expect(Page.Locator("table")).ToContainTextAsync("Göteborg");
        await Expect(Page.Locator(".error-report")).ToHaveCountAsync(0);
        Assert.IsEmpty(pageErrors, $"Uncaught JS errors: {string.Join(" | ", pageErrors)}");
    }

    private async Task CreateTwoLocations()
    {
        await Page.GotoAppAsync("/", Idle);
        await Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "New layout" }).ClickAsync();
        await Page.GotoAppAsync("/operation-locations", Idle);
        await AddLocation("Station", "Göteborg", "G");
        await Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save" }).ClickAsync();
        await AddLocation("Station", "Bruket", "Bru");
        await Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Save" }).ClickAsync();
        await Expect(Page.Locator("table")).ToContainTextAsync("Bruket");
    }

    // Saving is debounced, so the store is read until it holds what was added. Polled from here rather than
    // with WaitForFunctionAsync: the store is read asynchronously, and a predicate returning a promise counts
    // as satisfied at once.
    private async Task<string> WaitForStored(string probe)
    {
        for (var attempt = 0; attempt < 50; attempt++)
        {
            var json = await Page.EvaluateAsync<string?>("""
                async (key) => {
                    const module = await import('/_content/Tellurian.Trains.Planning.Components/js/storage.js');
                    return await module.get(key);
                }
                """, StorageKey);
            if (json?.Contains(probe, StringComparison.Ordinal) == true) return json;
            await Page.WaitForTimeoutAsync(100);
        }
        Assert.Fail($"The stored plan never contained {probe}.");
        return "";
    }

    private ILocator Field(string label) =>
        Page.Locator(".field", new PageLocatorOptions { HasTextString = label });

    private async Task AddLocation(string type, string name, string signature)
    {
        await Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Add new" }).ClickAsync();
        await Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = type, Exact = true }).ClickAsync();
        await Field("Name").Locator("input").First.FillAsync(name);
        await Field("Signature").Locator("input").FillAsync(signature);
    }
}
