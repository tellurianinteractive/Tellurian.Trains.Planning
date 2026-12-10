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

        // Labels are ordered by station: Munkeröd's (train 101) first, then Stilkøbing's (train 102, the return).
        var label = Page.Locator(".startlabel").First;
        await Expect(label.Locator(".traction .heading")).ToHaveCountAsync(2);
        foreach (var heading in await label.Locator(".traction .heading").AllInnerTextsAsync())
            Assert.AreEqual("Locomotive", heading.Trim());
        foreach (var identity in await label.Locator(".traction .identity").AllInnerTextsAsync())
            Assert.Contains("BR 218", identity, StringComparison.Ordinal);
        await Expect(label.Locator(".duty")).ToHaveCountAsync(2);
        await Expect(label.Locator(".arrived")).ToHaveCountAsync(0);

        // The return train's loco arrived as train 101, named on the line below its heading.
        var returnLabel = Page.Locator(".startlabel").Nth(1);
        await Expect(returnLabel.Locator(".arrived .heading").First).ToHaveTextAsync("Arrived as train");
        await Expect(returnLabel.Locator(".arrived .identity").First).ToContainTextAsync("101");

        // Each half hides what does not fit, so content taller than the half would be lost on the card.
        var cut = await Page.EvaluateAsync<int>(
            "() => [...document.querySelectorAll('.startlabel .half')].filter(half => half.scrollHeight > half.clientHeight + 1).length");
        Assert.AreEqual(0, cut, "Halves with content cut off.");    }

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

    // Munkeröd (manned) ⇄ Stilkøbing (manned): passenger train 101 leaves Munkeröd track 1 at 05:30 and 102 returns
    // from Stilkøbing at 06:30, both worked by locomotive BR 218 on one schedule and driven by one duty. Labels are
    // printed for every train at every station.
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

        var passenger = timetable.TrainCategories.First(c => c.IsPassenger);
        var forward = AddTrain(timetable, 1, 101, passenger, munkerod, stilkobing, Time.FromHourAndMinute(5, 30));
        var back = AddTrain(timetable, 2, 102, passenger, stilkobing, munkerod, Time.FromHourAndMinute(6, 30));
        plan.Reconcile();

        var schedule = plan.CreateSchedule();
        schedule.Append(forward.AsTrainPart);
        schedule.Append(back.AsTrainPart);
        plan.AssignVehicle(schedule, plan.CreateVehicle(ScheduledObjectType.Locomotive, "BR 218", 1, null));
        var duty = plan.CreateDriverDuty();
        foreach (var part in schedule.Parts) duty.Add(part);

        return Tellurian.Trains.Models.Timetables.Json.PlanFile.Write(plan);
    }

    private static Train AddTrain(Timetable timetable, int id, int number, TrainCategory category, Station from, Station to, Time departure)
    {
        var train = new Train(id, number) { Category = category };
        train.Add(new StationCall(id * 10 + 1, from["1"], departure.AddMinutes(-10), departure));
        train.Add(new StationCall(id * 10 + 2, to["1"], departure.AddMinutes(15), departure.AddMinutes(20))).IsArrival = true;
        timetable.Add(train);
        return train;
    }

    private static Station NewStation(int id, string name, string signature)
    {
        var station = new Station(id, name, signature) { IsManned = true };
        station.Add(new StationTrack(id * 10, "1") { DisplayOrder = 1 });
        return station;
    }
}
