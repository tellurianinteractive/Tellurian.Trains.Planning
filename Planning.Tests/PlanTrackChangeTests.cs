using Tellurian.Trains.Planning.Timetables;

namespace Tellurian.Trains.Planning.Tests;

/// <summary>
/// Putting a call on another track lets the train's times follow (<c>Plan.MoveToTrack</c>): a train runs a station
/// track at the lower of its own speed and the track's limit, so a slow siding makes it later, and the change is
/// refused as a whole when it would take the train outside the plan's operating window.
/// </summary>
/// <remarks>
/// With the default settings a passenger train at 100 km/h runs 0.25 m/s, five times faster on the fast clock. Malmö to
/// Lund (10 m) takes 3 1/3 minutes, Lund to Eslöv (8 m) 2 2/3. A 6 m siding limited to 40 km/h (0.15 m/s) takes
/// 3 1/3 minutes, half of it on each side of the station's midpoint.
/// </remarks>
[TestClass]
public sealed class PlanTrackChangeTests
{
    private static readonly Time Start = Time.FromHourAndMinute(8, 0);

    private static TrainCategory Passenger => new() { Id = 1, Name = "Passenger", Prefix = "P", Content = TrainContent.Passenger, DefaultSpeed = 100, DefaultPreparationMinutes = 10, DefaultFinishingMinutes = 10 };

    private static (Plan Plan, Train Train, StationCall AtLund, StationTrack Siding) Create()
    {
        var layout = TestLayoutFactory.CreateSimpleLayout();
        var plan = new Plan("Test", TestLayoutFactory.NewTimetable("Test", layout));
        var lund = layout.OperationLocations.First(l => l.Signature == "Lu");
        foreach (var track in layout.OperationLocations.SelectMany(l => l.Tracks)) track.Length = 0;
        var train = plan.Create(Passenger, layout.OperationLocations.First(l => l.Signature == "M2"), layout.OperationLocations.First(l => l.Signature == "Hm"), Start)!;
        var atLund = train.CallsInRunOrder[1];
        var siding = lund.Tracks.First(t => !ReferenceEquals(t, atLund.Track));
        siding.Length = 6;
        siding.SpeedLimit = 40;
        return (plan, train, atLund, siding);
    }

    private static (Time Arrival, Time Departure)[] TimesOf(Train train) =>
        [.. train.CallsInRunOrder.Select(c => (c.Arrival, c.Departure))];

    [TestMethod]
    public void ASlowSidingMakesTheCallAndEveryLaterCallLater()
    {
        var (plan, train, atLund, siding) = Create();
        var before = TimesOf(train);

        Assert.AreEqual(TrackChangeOutcome.Moved, plan.MoveToTrack(atLund, siding));

        // Arriving: 3 1/3 rounds to 3, with half the siding 5. Departing: 2 2/3 rounds to 3, with half the siding 4.
        var after = TimesOf(train);
        Assert.AreSame(siding, atLund.Track);
        Assert.AreEqual(before[0], after[0], "The origin is not moved.");
        Assert.AreEqual(before[1].Arrival.AddMinutes(2), after[1].Arrival);
        Assert.AreEqual(before[1].Departure.AddMinutes(2), after[1].Departure, "The dwell is kept.");
        for (var i = 2; i < after.Length; i++)
        {
            Assert.AreEqual(before[i].Arrival.AddMinutes(3), after[i].Arrival, $"Arrival of call {i}.");
            Assert.AreEqual(before[i].Departure.AddMinutes(3), after[i].Departure, $"Departure of call {i}.");
        }
    }

    [TestMethod]
    public void MovingBackGivesTheTimesBack()
    {
        var (plan, train, atLund, siding) = Create();
        var main = atLund.Track;
        var before = TimesOf(train);

        plan.MoveToTrack(atLund, siding);
        Assert.AreEqual(TrackChangeOutcome.Moved, plan.MoveToTrack(atLund, main));

        Assert.AreSequenceEqual(before, TimesOf(train));
    }

    [TestMethod]
    public void ATrackThatTakesNoLongerKeepsTheTimes()
    {
        var (plan, train, atLund, siding) = Create();
        siding.Length = 0;
        var before = TimesOf(train);

        Assert.AreEqual(TrackChangeOutcome.Moved, plan.MoveToTrack(atLund, siding));

        Assert.AreSame(siding, atLund.Track);
        Assert.AreSequenceEqual(before, TimesOf(train));
    }

    [TestMethod]
    public void TheSameTrackChangesNothing()
    {
        var (plan, _, atLund, _) = Create();

        Assert.AreEqual(TrackChangeOutcome.Unchanged, plan.MoveToTrack(atLund, atLund.Track));
    }

    [TestMethod]
    public void AChangeThatWouldEndAfterThePlanIsRefusedAndNothingChanges()
    {
        var (plan, train, atLund, siding) = Create();
        plan.Timetable.Settings.General.AllowPlanTimeExtend = false;
        plan.Timetable.Settings.General.EndTime = train.DriverEndTime.Value;
        var main = atLund.Track;
        var before = TimesOf(train);

        Assert.AreEqual(TrackChangeOutcome.Refused, plan.MoveToTrack(atLund, siding));

        Assert.AreSame(main, atLund.Track);
        Assert.AreSequenceEqual(before, TimesOf(train));
    }

    [TestMethod]
    public void UpdatingTheTimingsAgreesWithTheTrackChange()
    {
        var (plan, train, atLund, siding) = Create();
        plan.MoveToTrack(atLund, siding);
        var afterMove = TimesOf(train);

        Assert.IsNotNull(plan.UpdateTimings(train));

        Assert.AreSequenceEqual(afterMove, TimesOf(train));
    }

    // A slow siding at another location of the train, like the one at Lund.
    private static StationTrack SidingAt(StationCall call)
    {
        var siding = call.OperationLocation.Tracks.First(t => !ReferenceEquals(t, call.Track));
        siding.Length = 6;
        siding.SpeedLimit = 40;
        return siding;
    }

    [TestMethod]
    public void MovingTheOriginKeepsItsTimesAndMovesOnlyTheLaterCalls()
    {
        var (plan, train, _, _) = Create();
        var origin = train.CallsInRunOrder[0];
        var siding = SidingAt(origin);
        var before = TimesOf(train);

        Assert.AreEqual(TrackChangeOutcome.Moved, plan.MoveToTrack(origin, siding));

        // Only the departing leg changes: 3 1/3 rounds to 3, with half the siding 5.
        var after = TimesOf(train);
        Assert.AreEqual(before[0], after[0], "The origin keeps its times.");
        for (var i = 1; i < after.Length; i++)
        {
            Assert.AreEqual(before[i].Arrival.AddMinutes(2), after[i].Arrival, $"Arrival of call {i}.");
            Assert.AreEqual(before[i].Departure.AddMinutes(2), after[i].Departure, $"Departure of call {i}.");
        }
    }

    [TestMethod]
    public void MovingTheTerminusMovesOnlyItsOwnTimesAndKeepsItsDwell()
    {
        var (plan, train, _, _) = Create();
        var terminus = train.CallsInRunOrder[^1];
        var siding = SidingAt(terminus);
        var before = TimesOf(train);

        Assert.AreEqual(TrackChangeOutcome.Moved, plan.MoveToTrack(terminus, siding));

        // Only the arriving leg changes: 4 minutes, with half the siding 5 2/3, which rounds to 6.
        var after = TimesOf(train);
        for (var i = 0; i < after.Length - 1; i++) Assert.AreEqual(before[i], after[i], $"Call {i} keeps its times.");
        Assert.AreEqual(before[^1].Arrival.AddMinutes(2), after[^1].Arrival);
        Assert.AreEqual(before[^1].Departure.AddMinutes(2), after[^1].Departure, "The dwell is kept.");
    }

    [TestMethod]
    public void APassThroughMovedToASlowSidingIsLaterAndMovesTheLaterCalls()
    {
        var (plan, train, atLund, siding) = Create();
        atLund.IsArrival = false;
        atLund.IsDeparture = false;
        Assert.IsFalse(atLund.IsStop);
        var before = TimesOf(train);

        Assert.AreEqual(TrackChangeOutcome.Moved, plan.MoveToTrack(atLund, siding));

        // Arriving: 3 1/3 becomes 5, two minutes more; departing: 2 2/3 becomes 4 1/3, which rounds one minute more.
        var after = TimesOf(train);
        Assert.AreEqual(before[1].Arrival.AddMinutes(2), after[1].Arrival);
        Assert.AreEqual(before[1].Departure.AddMinutes(2), after[1].Departure);
        for (var i = 2; i < after.Length; i++) Assert.AreEqual(before[i].Arrival.AddMinutes(3), after[i].Arrival, $"Arrival of call {i}.");
    }

    [TestMethod]
    public void WithPlanTimesExtendedAutomaticallyTheEndTimeIsWidenedInsteadOfRefused()
    {
        var (plan, train, atLund, siding) = Create();
        var general = plan.Timetable.Settings.General;
        general.AllowPlanTimeExtend = true;
        general.EndTime = train.DriverEndTime.Value;
        var endBefore = general.EndTime;

        Assert.AreEqual(TrackChangeOutcome.Moved, plan.MoveToTrack(atLund, siding));

        Assert.AreSame(siding, atLund.Track);
        Assert.IsGreaterThan(endBefore, general.EndTime);
        Assert.AreEqual(train.DriverEndTime.Value, general.EndTime);
    }

    [TestMethod]
    public void ATrackAtAnotherLocationIsRefusedAndNothingChanges()
    {
        var (plan, train, atLund, _) = Create();
        var elsewhere = train.CallsInRunOrder[2].OperationLocation.Tracks[0];
        var main = atLund.Track;
        var before = TimesOf(train);

        Assert.AreEqual(TrackChangeOutcome.Refused, plan.MoveToTrack(atLund, elsewhere));

        Assert.AreSame(main, atLund.Track);
        Assert.AreSequenceEqual(before, TimesOf(train));
    }
}
