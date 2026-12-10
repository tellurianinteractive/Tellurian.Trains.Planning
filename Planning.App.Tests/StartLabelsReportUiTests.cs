using Microsoft.Playwright;
using Tellurian.Trains.Models.Timetables;
using static Microsoft.Playwright.Assertions;

namespace Tellurian.Trains.Planning.App.Tests;

/// <summary>
/// End-to-end cover for the Start labels report: a label names the locomotive that takes the train out and the
/// duty that drives it, on both halves of the folded card, and nothing on a half is cut off by its edge.
/// </summary>
[TestClass]
public sealed class StartLabelsReportUiTests : PlaywrightTestBase
{
    private const string ScheduleStorageKey = "planning.schedule.v2";

    private static PageGotoOptions Idle => new() { WaitUntil = WaitUntilState.NetworkIdle };

    [TestMethod]
    public async Task A_label_names_the_locomotive_and_the_duty_on_both_halves()
    {
        await OpenTheReportAsync();

        var label = Page.Locator(".startlabel").First;
        await Expect(label.Locator(".traction")).ToHaveCountAsync(2);
        foreach (var traction in await label.Locator(".traction").AllInnerTextsAsync())
        {
            Assert.Contains("Locomotive", traction, StringComparison.Ordinal);
            Assert.Contains("BR 218", traction, StringComparison.Ordinal);
        }
        await Expect(label.Locator(".duty")).ToHaveCountAsync(2);

        // Each half hides what does not fit, so content taller than the half would be lost on the card.
        var cut = await Page.EvaluateAsync<int>(
            "() => [...document.querySelectorAll('.startlabel .half')].filter(half => half.scrollHeight > half.clientHeight + 1).length");
        Assert.AreEqual(0, cut, "Halves with content cut off.");
    }

    private async Task OpenTheReportAsync()
    {
        // The app boots on its own plan, so the one under test is put in the store it reads.
        await Page.GotoAppAsync("/", Idle);
        await Page.EvaluateAsync(
            """
            async ([key, json]) => {
                const module = await import('/_content/Tellurian.Trains.Planning.Components/js/storage.js');
                await module.set(key, json);
            }
            """,
            new[] { ScheduleStorageKey, PlanJsonText() });
        await Page.GotoAppAsync("/start-labels-report", Idle);
        await Expect(Page.Locator(".startlabel").First).ToBeVisibleAsync();
    }

    // Munkeröd (manned) → Stilkøbing (manned): one passenger train leaving Munkeröd track 1 at 05:30, worked by
    // locomotive BR 218 and driven by one duty. Labels are printed for every train at every station.
    private static string PlanJsonText()
    {
        var plan = PlanFactory.CreatePlan("Start labels", "en");
        var timetable = plan.Timetable!;
        var layout = timetable.Layout;
        foreach (var category in timetable.TrainCategories) category.StartLabels = StartLabelPrinting.All;
        var munkerod = (Station)layout.Add(NewStation(1, "Munkeröd", "Mkd"));
        var stilkobing = (Station)layout.Add(NewStation(2, "Stilkøbing", "Stk"));
        foreach (var station in new[] { munkerod, stilkobing }) timetable.EnsurePlanningOf(station).StartLabels = StartLabelPrinting.All;
        layout.Add(new TrackStretch(1, munkerod, stilkobing, 10));

        var departure = Time.FromHourAndMinute(5, 30);
        var train = new Train(1, 101) { Category = timetable.TrainCategories.First(c => c.IsPassenger) };
        train.Add(new StationCall(11, munkerod["1"], departure.AddMinutes(-10), departure));
        train.Add(new StationCall(12, stilkobing["1"], departure.AddMinutes(15), departure.AddMinutes(20))).IsArrival = true;
        timetable.Add(train);
        plan.Reconcile();

        var schedule = plan.CreateSchedule();
        schedule.Append(train.AsTrainPart);
        plan.AssignVehicle(schedule, plan.CreateVehicle(ScheduledObjectType.Locomotive, "BR 218", 1, null));
        plan.CreateDriverDuty().Add(schedule.Parts.Single());

        return Tellurian.Trains.Models.Timetables.Json.PlanFile.Write(plan);
    }

    private static Station NewStation(int id, string name, string signature)
    {
        var station = new Station(id, name, signature) { IsManned = true };
        station.Add(new StationTrack(id * 10, "1") { DisplayOrder = 1 });
        return station;
    }
}
