using Microsoft.Playwright;
using Tellurian.Trains.Models.Timetables;
using static Microsoft.Playwright.Assertions;

namespace Tellurian.Trains.Planning.App.Tests;

/// <summary>
/// End-to-end cover for train control by a train controller: a branch worked by a train controller at a desk of
/// its own gets a dispatch list of its own, and the loco driver's duty booklet tells them when to report to the
/// controller and ask to run on.
/// </summary>
[TestClass]
public sealed class TrainControllerUiTests : PlaywrightTestBase
{
    private const string ScheduleStorageKey = "planning.schedule.v2";
    private const string ControllerName = "Zugleiter Nebenbahn";

    private static PageGotoOptions Idle => new() { WaitUntil = WaitUntilState.NetworkIdle };

    [TestMethod]
    public async Task The_desk_controller_gets_a_dispatch_list_of_its_own()
    {
        await SeedAsync();
        await Page.GotoAppAsync("/station-dispatch-report", Idle);

        var desk = Page.Locator(".dispatchlist").Filter(new() { Has = Page.Locator(".heading .name", new() { HasText = ControllerName }) });
        await Expect(desk).ToHaveCountAsync(1);
        var heading = desk.Locator(".heading");
        await Expect(heading.Locator(".phone")).ToHaveTextAsync("12");
        await Expect(heading.Locator(".worked")).ToHaveTextAsync("Bravo, Charlie, Echo");
        await Expect(heading.Locator(".neighbours")).ToContainTextAsync("Juliet");
        // The permission to run onto the branch at the junction Juliet, one arrival and one departure at Bravo and
        // Charlie, and the arrival at Echo, all marked with their signatures.
        await Expect(desk.Locator("tbody tr")).ToHaveCountAsync(6);
        await Expect(desk.Locator("td.track", new() { HasText = "J 1" })).ToHaveCountAsync(1);
        await Expect(desk.Locator("td.track", new() { HasText = "B 1" })).ToHaveCountAsync(2);
        await Expect(desk.Locator("td.track", new() { HasText = "E 1" })).ToHaveCountAsync(1);
    }

    [TestMethod]
    public async Task The_junction_list_names_the_desk_controller_with_its_number()
    {
        await SeedAsync();
        await Page.GotoAppAsync("/station-dispatch-report", Idle);

        var junction = Page.Locator(".dispatchlist").Filter(new() { Has = Page.Locator(".heading .name", new() { HasTextRegex = new("^Juliet") }) });
        await Expect(junction.First).ToBeVisibleAsync();
        await Expect(junction.First.Locator(".heading .neighbour")).ToHaveTextAsync($"{ControllerName} 12");
    }

    [TestMethod]
    public async Task The_duty_booklet_tells_the_loco_driver_to_report_to_the_train_controller()
    {
        await SeedAsync();
        await Page.GotoAppAsync("/driver-duties-report", Idle);

        await Expect(Page.GetByText("Report arrival to the train controller (☎ 12).").First).ToBeVisibleAsync();
        await Expect(Page.GetByText("Ask the train controller (☎ 12) for permission to run to Charlie.").First).ToBeVisibleAsync();
        await Expect(Page.GetByText("Ask the train controller (☎ 12) for permission to run to Echo.").First).ToBeVisibleAsync();
    }

    private async Task SeedAsync()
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
    }

    // Juliet (manned, ☎ 10) — Bravo — Charlie — Echo, the last three unmanned and worked by the train controller at
    // a desk of its own (☎ 12). One passenger train runs from Juliet to Echo, standing at Bravo and Charlie, worked
    // by one locomotive and driven by one duty.
    private static string PlanJsonText()
    {
        var plan = PlanFactory.CreatePlan("Branch", "en");
        var timetable = plan.Timetable!;
        var layout = timetable.Layout;
        var juliet = (Station)layout.Add(NewStation(1, "Juliet", "J", manned: true));
        var bravo = (Station)layout.Add(NewStation(2, "Bravo", "B", manned: false));
        var charlie = (Station)layout.Add(NewStation(3, "Charlie", "C", manned: false));
        var echo = (Station)layout.Add(NewStation(4, "Echo", "E", manned: false));
        Station[] line = [juliet, bravo, charlie, echo];
        for (var i = 0; i < line.Length - 1; i++) layout.Add(new TrackStretch(i + 1, line[i], line[i + 1], 10));
        timetable.EnsurePlanningOf(juliet).PhoneNumber = 10;

        var controller = timetable.CreateTrainController(ControllerName);
        controller.PhoneNumber = 12;
        foreach (var station in new[] { bravo, charlie, echo }) timetable.SetTrainController(station, controller);
        timetable.DispatchStretches = timetable.CreateDispatchStretches();

        var start = Time.FromHourAndMinute(8, 0);
        var train = new Train(1, 101) { Category = timetable.TrainCategories.First(c => c.IsPassenger) };
        for (var i = 0; i < line.Length; i++)
        {
            var arrival = start.AddMinutes(i * 10);
            var call = train.Add(new StationCall(10 + i, line[i]["1"], arrival, arrival.AddMinutes(2)));
            call.IsArrival = i > 0;
            call.IsDeparture = i < line.Length - 1;
        }
        timetable.Add(train);
        plan.Reconcile();

        var schedule = plan.CreateSchedule();
        schedule.Append(train.AsTrainPart);
        plan.AssignVehicle(schedule, plan.CreateVehicle(ScheduledObjectType.Locomotive, "Y1", 1, null));
        plan.CreateDriverDuty().Add(schedule.Parts.Single());

        return Tellurian.Trains.Models.Timetables.Json.PlanFile.Write(plan);
    }

    private static Station NewStation(int id, string name, string signature, bool manned)
    {
        var station = new Station(id, name, signature) { IsManned = manned, HasPassengerExchange = true };
        station.Add(new StationTrack(id * 10, "1") { DisplayOrder = 1 });
        return station;
    }
}
