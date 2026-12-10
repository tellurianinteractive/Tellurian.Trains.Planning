using Tellurian.Trains.Planning.Timetables;

namespace Tellurian.Trains.Planning.Tests;

/// <summary>
/// Moving a whole train by dragging its line in the graphical timetable: the preview drawn while dragging
/// (<c>TimesAfterMove</c>) is what <c>Plan.Move</c> saves, and the move is kept under twelve hours either way.
/// </summary>
[TestClass]
public sealed class TrainMoveTests
{
    private static readonly Time Start = Time.FromHourAndMinute(8, 0);

    private static TrainCategory Passenger => new() { Id = 1, Name = "Passenger", Prefix = "P", Content = TrainContent.Passenger, DefaultSpeed = 100, DefaultPreparationMinutes = 10, DefaultFinishingMinutes = 10 };

    private static Plan SimplePlan()
    {
        var layout = TestLayoutFactory.CreateSimpleLayout();
        return new Plan("Test", TestLayoutFactory.NewTimetable("Test", layout));
    }

    // Malmö -> Hässleholm over Lund and Eslöv: four calls.
    private static Train MalmöToHässleholm(Plan plan) =>
        plan.Create(Passenger, plan.Layout.OperationLocations.First(l => l.Signature == "M2"), plan.Layout.OperationLocations.First(l => l.Signature == "Hm"), Start)!;

    private static (Time Arrival, Time Departure)[] TimesOf(Train train) =>
        [.. train.CallsInRunOrder.Select(c => (c.Arrival, c.Departure))];

    [TestMethod]
    public void ThePreviewMovesEveryTimeAndChangesNothing()
    {
        var plan = SimplePlan();
        var train = MalmöToHässleholm(plan);
        var before = TimesOf(train);

        var preview = train.TimesAfterMove(-7);

        Assert.AreSequenceEqual(before, TimesOf(train), "The train itself is untouched.");
        Assert.HasCount(before.Length, preview);
        for (var i = 0; i < before.Length; i++)
        {
            Assert.AreSame(train.CallsInRunOrder[i], preview[i].Call);
            Assert.AreEqual(before[i].Arrival.AddMinutes(-7), preview[i].Arrival, $"Arrival of call {i}.");
            Assert.AreEqual(before[i].Departure.AddMinutes(-7), preview[i].Departure, $"Departure of call {i}.");
        }
    }

    [TestMethod]
    public void ThePreviewIsWhatTheMoveSaves()
    {
        var plan = SimplePlan();
        var train = MalmöToHässleholm(plan);
        var preview = train.TimesAfterMove(25).Select(t => (t.Arrival, t.Departure)).ToArray();

        Assert.IsNotNull(plan.Move(train, TrainExtensionsForMove.ClampMove(25)));

        Assert.AreSequenceEqual(preview, TimesOf(train));
    }

    [TestMethod]
    public void AMoveIsKeptUnderTwelveHoursEitherWay()
    {
        var plan = SimplePlan();
        var train = MalmöToHässleholm(plan);

        Assert.AreEqual(StationCallExtensionsForTimeShift.MaxShiftMinutes, TrainExtensionsForMove.ClampMove(20 * 60));
        Assert.AreEqual(-StationCallExtensionsForTimeShift.MaxShiftMinutes, TrainExtensionsForMove.ClampMove(-20 * 60));
        Assert.AreEqual(train.CallsInRunOrder[0].Departure.AddMinutes(StationCallExtensionsForTimeShift.MaxShiftMinutes), train.TimesAfterMove(20 * 60)[0].Departure);
    }
}
