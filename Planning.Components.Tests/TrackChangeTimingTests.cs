using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Tellurian.Trains.Planning.Components.Pages;

namespace Tellurian.Trains.Planning.Components.Tests;

/// <summary>
/// Dropping a train on another track on the track occupancy board lets its times follow the track's speed: a slow
/// siding makes it later, and a change that would take it outside the plan's end time is refused with a message.
/// </summary>
/// <remarks>
/// Train 101 runs Alpha — Beta (10 m) and arrives at Beta 08:30. A 6 m siding at Beta limited to 40 km/h adds half of
/// 3 1/3 fast-clock minutes to the arriving leg, so the leg of 3 1/3 minutes, which rounded to 3, becomes 5.
/// </remarks>
[TestClass]
public sealed class TrackChangeTimingTests
{
    private static (Plan Plan, StationTrack Siding) CreatePlan()
    {
        var plan = GraphInteractionFixture.CreatePlan();
        var beta = (Station)plan.Layout.OperationLocations.First(l => l.Signature == "B");
        var siding = new StationTrack(22, "2", isMain: false, isScheduled: true) { DisplayOrder = 2, Length = 6, SpeedLimit = 40 };
        beta.Add(siding);
        return (plan, siding);
    }

    private static StationCall ArrivalAtBeta(Plan plan) =>
        plan.Timetable.Trains.Single(t => t.Id == GraphInteractionFixture.FirstTrainId).CallsInRunOrder[^1];

    private static async Task DropOnSidingAsync(IRenderedComponent<TrackOccupancyTab> tab)
    {
        var block = tab.FindAll(".block.call").Single(b => (b.GetAttribute("title") ?? "").Contains("Beta 1  08:30", StringComparison.Ordinal));
        await block.TriggerEventAsync("ondragstart", new DragEventArgs());
        var sidingRow = tab.FindAll("section.station")
            .Single(s => s.QuerySelector(".station-name")?.TextContent == "Beta")
            .QuerySelectorAll(".track-row")
            .Single(r => r.QuerySelector(".name-cell")?.TextContent == "2");
        await sidingRow.QuerySelector(".lanes")!.TriggerEventAsync("ondrop", new DragEventArgs());
    }

    [TestMethod]
    public async Task DroppingATrainOnASlowSidingMakesItArriveLater()
    {
        var (plan, siding) = CreatePlan();
        await using var context = GraphInteractionFixture.NewContext(plan);
        var tab = context.Render<TrackOccupancyTab>();

        await DropOnSidingAsync(tab);

        var call = ArrivalAtBeta(plan);
        Assert.AreSame(siding, call.Track);
        Assert.AreEqual(Time.FromHourAndMinute(8, 32), call.Arrival);
        Assert.AreEqual(Time.FromHourAndMinute(8, 33), call.Departure);
        Assert.IsEmpty(tab.FindAll("p.error"));
    }

    [TestMethod]
    public async Task ADropThatWouldEndAfterThePlanIsRefusedWithAMessage()
    {
        var (plan, _) = CreatePlan();
        plan.Timetable.Settings.General.AllowPlanTimeExtend = false;
        plan.Timetable.Settings.General.EndTime = TimeSpan.FromHours(8) + TimeSpan.FromMinutes(31);
        // The second train would end after the shortened plan; take it away so only the dropped train counts.
        plan.Timetable.Trains.Remove(plan.Timetable.Trains.Single(t => t.Id == GraphInteractionFixture.SecondTrainId));
        await using var context = GraphInteractionFixture.NewContext(plan);
        var original = ArrivalAtBeta(plan).Track;
        var tab = context.Render<TrackOccupancyTab>();

        await DropOnSidingAsync(tab);

        var call = ArrivalAtBeta(plan);
        Assert.AreSame(original, call.Track);
        Assert.AreEqual(Time.FromHourAndMinute(8, 30), call.Arrival);
        Assert.AreEqual("TrackChangeRefused", tab.Find("p.error").TextContent);
    }
}
