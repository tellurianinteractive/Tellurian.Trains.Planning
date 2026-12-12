using Microsoft.Playwright;
using Tellurian.Trains.Models.Timetables;
using static Microsoft.Playwright.Assertions;

namespace Tellurian.Trains.Planning.App.Tests;

/// <summary>
/// A return train departing before the vehicles can turn round is warned about in the Add train dialog, and created
/// when the planner confirms. The minimum comes from the train category, entered on its tab.
/// </summary>
[TestClass]
public sealed class TurnaroundUiTests : PlaywrightTestBase
{
    private const string ScheduleStorageKey = "planning.schedule.v2";

    private static PageGotoOptions Idle => new() { WaitUntil = WaitUntilState.NetworkIdle };

    [TestMethod]
    public async Task A_return_that_is_too_early_is_warned_about_and_created_only_when_confirmed()
    {
        await SeedPlanAsync();
        await Page.GotoAppAsync("/categories", Idle);
        await Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Edit" }).First.ClickAsync();
        var minimum = Page.Locator(".field", new PageLocatorOptions { HasTextString = "Minimum turnaround" }).Locator("input");
        await minimum.FillAsync("60");
        await minimum.PressAsync("Tab");

        await Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Trains", Exact = true }).ClickAsync();
        await Page.Locator("button", new PageLocatorOptions { HasTextString = "Add train" }).ClickAsync();
        var dialog = Page.Locator(".add-train-dialog");
        await dialog.Locator("select").Nth(1).SelectOptionAsync(new SelectOptionValue { Index = 1 });
        await dialog.Locator("select").Nth(2).SelectOptionAsync(new SelectOptionValue { Index = 2 });
        await FillAsync(dialog.Locator("input.time").First, "08:00");
        await dialog.Locator("fieldset input[type=checkbox]").First.CheckAsync();
        await dialog.Locator("fieldset input[type=checkbox]").Nth(1).UncheckAsync();
        await FillAsync(dialog.Locator("fieldset input.time"), "09:00");

        await dialog.Locator("button.primary").ClickAsync();

        await Expect(dialog.Locator("p.warning")).ToContainTextAsync("need at least 60 to turn round");
        await Expect(Page.Locator("tr.train")).ToHaveCountAsync(0);

        // A changed time is judged anew, so the warning no longer applies.
        await FillAsync(dialog.Locator("fieldset input.time"), "09:01");
        await Expect(dialog.Locator("p.warning")).ToHaveCountAsync(0);

        await dialog.Locator("button.primary").ClickAsync();
        await Expect(dialog.Locator("button.primary")).ToHaveTextAsync("Create anyway");
        await dialog.Locator("button.primary").ClickAsync();

        await Expect(dialog).ToHaveCountAsync(0);
        await Expect(Page.GetByText("(2)")).ToHaveCountAsync(1);
    }

    private static async Task FillAsync(ILocator input, string text)
    {
        await input.FillAsync(text);
        await input.PressAsync("Tab");
    }

    private async Task SeedPlanAsync()
    {
        await Page.GotoAppAsync("/", Idle);
        await Page.EvaluateAsync(
            """
            async ([key, json]) => {
                const module = await import('/_content/Tellurian.Trains.Planning.Components/js/storage.js');
                await module.set(key, json);
            }
            """,
            new[] { ScheduleStorageKey, PlanJsonText() });
    }

    private static string PlanJsonText()
    {
        var plan = PlanFactory.CreatePlan("Turnaround", "en");
        var timetable = plan.Timetable!;
        timetable.TrainCategories.Clear();
        timetable.TrainCategories.Add(new TrainCategory { Id = 1, Name = "Shuttle", Prefix = "P", Content = TrainContent.Passenger });
        var alpha = (Station)timetable.Layout.Add(NewStation(1, "Alpha", "A"));
        var beta = (Station)timetable.Layout.Add(NewStation(2, "Beta", "B"));
        timetable.Layout.Add(new TrackStretch(1, alpha, beta, 10));
        plan.Reconcile();
        return Tellurian.Trains.Models.Timetables.Json.PlanFile.Write(plan);
    }

    private static Station NewStation(int id, string name, string signature)
    {
        var station = new Station(id, name, signature) { IsManned = true };
        station.Add(new StationTrack(id * 10, "1") { DisplayOrder = 1 });
        return station;
    }
}
