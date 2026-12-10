using Tellurian.Trains.Planning.Timetables;

namespace Tellurian.Trains.Planning.Tests;

/// <summary>
/// Dragging a time handle in the graphical timetable (<c>Plan.ShiftCallTime</c>): a departure carries every later
/// time with it, an arrival every earlier time, the origin's arrival and the destination's departure move alone,
/// and a call never ends up departing before it arrives. Also the preview drawn while dragging, and writing kept
/// times back to undo a drag (<c>TrainExtensionsForTimes</c>, <c>PlanExtensionsForTimes</c>).
/// </summary>
[TestClass]
public class PlanCallTimeShiftTests
{
    private static readonly Time Start = Time.FromHourAndMinute(8, 0);

    private static TrainCategory Passenger => new() { Id = 1, Name = "Passenger", Prefix = "P", Content = TrainContent.Passenger, DefaultSpeed = 100, DefaultPreparationMinutes = 10, DefaultFinishingMinutes = 10 };

    private static Plan SimplePlan(bool extend = false, bool roundTheClock = false)
    {
        var layout = TestLayoutFactory.CreateSimpleLayout();
        var plan = new Plan("Test", TestLayoutFactory.NewTimetable("Test", layout));
        plan.Timetable.Settings.General.AllowPlanTimeExtend = extend;
        plan.Timetable.Settings.General.RunsOverMidnight = roundTheClock;
        return plan;
    }

    private static OperationLocation Location(Plan plan, string signature) =>
        plan.Layout.OperationLocations.First(l => l.Signature == signature);

    // Malmö -> Hässleholm over Lund and Eslöv: four calls.
    private static Train MalmöToHässleholm(Plan plan, Time? start = null) =>
        plan.Create(Passenger, Location(plan, "M2"), Location(plan, "Hm"), start ?? Start)!;

    private static (Time Arrival, Time Departure)[] TimesOf(Train train) =>
        [.. train.CallsInRunOrder.Select(c => (c.Arrival, c.Departure))];

    private static void AssertMoved((Time Arrival, Time Departure)[] before, Train train, Func<int, CallTimeKind, int> expectedMinutes)
    {
        var after = TimesOf(train);
        Assert.HasCount(before.Length, after);
        for (var i = 0; i < after.Length; i++)
        {
            Assert.AreEqual(before[i].Arrival.AddMinutes(expectedMinutes(i, CallTimeKind.Arrival)), after[i].Arrival, $"Arrival of call {i}.");
            Assert.AreEqual(before[i].Departure.AddMinutes(expectedMinutes(i, CallTimeKind.Departure)), after[i].Departure, $"Departure of call {i}.");
        }
    }

    [TestMethod]
    public void ADepartureHandleMovesThatDepartureAndEveryLaterTimeIncludingTheEndOfDuty()
    {
        var plan = SimplePlan();
        var train = MalmöToHässleholm(plan);
        var before = TimesOf(train);

        Assert.IsNotNull(plan.ShiftCallTime(train.CallsInRunOrder[1], CallTimeKind.Departure, 5));

        AssertMoved(before, train, (i, kind) => i > 1 || (i == 1 && kind == CallTimeKind.Departure) ? 5 : 0);
    }

    [TestMethod]
    public void AnArrivalHandleMovesThatArrivalAndEveryEarlierTimeIncludingTheStartOfDuty()
    {
        var plan = SimplePlan();
        var train = MalmöToHässleholm(plan);
        var before = TimesOf(train);

        Assert.IsNotNull(plan.ShiftCallTime(train.CallsInRunOrder[2], CallTimeKind.Arrival, -4));

        AssertMoved(before, train, (i, kind) => i < 2 || (i == 2 && kind == CallTimeKind.Arrival) ? -4 : 0);
    }

    [TestMethod]
    public void TheOriginDepartureHandleKeepsTheStartOfDutyAndMovesTheWholeRun()
    {
        var plan = SimplePlan();
        var train = MalmöToHässleholm(plan);
        var before = TimesOf(train);

        Assert.IsNotNull(plan.ShiftCallTime(train.CallsInRunOrder[0], CallTimeKind.Departure, 6));

        AssertMoved(before, train, (i, kind) => i == 0 && kind == CallTimeKind.Arrival ? 0 : 6);
    }

    [TestMethod]
    public void TheDestinationArrivalHandleKeepsTheEndOfDutyAndMovesTheWholeRunBeforeIt()
    {
        var plan = SimplePlan();
        var train = MalmöToHässleholm(plan);
        var before = TimesOf(train);
        var last = before.Length - 1;

        Assert.IsNotNull(plan.ShiftCallTime(train.CallsInRunOrder[^1], CallTimeKind.Arrival, -3));

        AssertMoved(before, train, (i, kind) => i == last && kind == CallTimeKind.Departure ? 0 : -3);
    }

    [TestMethod]
    public void TheFirstArrivalAloneOnlyChangesTheStartOfDuty()
    {
        var plan = SimplePlan();
        var train = MalmöToHässleholm(plan);
        var before = TimesOf(train);

        Assert.IsNotNull(plan.ShiftCallTime(train.CallsInRunOrder[0], CallTimeKind.Arrival, -7));

        AssertMoved(before, train, (i, kind) => i == 0 && kind == CallTimeKind.Arrival ? -7 : 0);
    }

    [TestMethod]
    public void TheLastDepartureAloneOnlyChangesTheEndOfDuty()
    {
        var plan = SimplePlan();
        var train = MalmöToHässleholm(plan);
        var before = TimesOf(train);
        var last = before.Length - 1;

        Assert.IsNotNull(plan.ShiftCallTime(train.CallsInRunOrder[^1], CallTimeKind.Departure, 8));

        AssertMoved(before, train, (i, kind) => i == last && kind == CallTimeKind.Departure ? 8 : 0);
    }

    [TestMethod]
    public void ADepartureIsNotMovedBeforeItsOwnArrivalNorAnArrivalAfterItsOwnDeparture()
    {
        var plan = SimplePlan();
        var train = MalmöToHässleholm(plan);
        var call = train.CallsInRunOrder[1];
        call.Departure = call.Arrival.AddMinutes(2);

        plan.ShiftCallTime(call, CallTimeKind.Departure, -30);
        Assert.AreEqual(call.Arrival, call.Departure, "The departure stops at the arrival.");

        call.Departure = call.Arrival.AddMinutes(3);
        plan.ShiftCallTime(call, CallTimeKind.Arrival, 30);
        Assert.AreEqual(call.Departure, call.Arrival, "The arrival stops at the departure.");
    }

    [TestMethod]
    public void APassThroughWithEqualTimesSplitsIntoAWaitWhenEitherTimeIsDragged()
    {
        var plan = SimplePlan();
        var train = MalmöToHässleholm(plan);
        var passThrough = train.CallsInRunOrder[1];
        passThrough.IsArrival = false;
        passThrough.IsDeparture = false;
        passThrough.Departure = passThrough.Arrival;
        var before = TimesOf(train);

        Assert.IsNotNull(plan.ShiftCallTime(passThrough, CallTimeKind.Departure, 3));
        AssertMoved(before, train, (i, kind) => i > 1 || (i == 1 && kind == CallTimeKind.Departure) ? 3 : 0);

        var waiting = TimesOf(train);
        Assert.IsNotNull(plan.ShiftCallTime(passThrough, CallTimeKind.Arrival, -2));
        AssertMoved(waiting, train, (i, kind) => i < 1 || (i == 1 && kind == CallTimeKind.Arrival) ? -2 : 0);
        Assert.IsFalse(passThrough.IsStop, "Waiting is not a stop.");
    }

    [TestMethod]
    public void ADepartureDraggedPastMidnightGoesOnTheNextDayAndKeepsTheRunOrder()
    {
        var plan = SimplePlan(roundTheClock: true);
        var train = MalmöToHässleholm(plan, Time.FromHourAndMinute(23, 20));
        var route = train.CallsInRunOrder.ToArray();
        var call = route[1];
        var minutes = (int)(TimeSpan.FromDays(1) - call.Departure.Value).TotalMinutes + 10;
        var expected = call.Departure.AddMinutes(minutes);

        Assert.IsNotNull(plan.ShiftCallTime(call, CallTimeKind.Departure, minutes));

        Assert.AreEqual(expected, call.Departure, "Ten past midnight on the next day.");
        Assert.AreEqual(1, call.Departure.Value.Days);
        Assert.AreSequenceEqual(route, train.CallsInRunOrder.ToArray());
    }

    [TestMethod]
    public void TheStartOfDutyDraggedBeforeMidnightWrapsTheTrainToTheEveningBefore()
    {
        var plan = SimplePlan(roundTheClock: true);
        var train = MalmöToHässleholm(plan, Time.FromHourAndMinute(0, 20));
        var origin = train.CallsInRunOrder[0];
        var minutes = -(int)origin.Arrival.Value.TotalMinutes - 10;

        Assert.IsNotNull(plan.ShiftCallTime(origin, CallTimeKind.Arrival, minutes));

        Assert.AreEqual(Time.FromHourAndMinute(23, 50), origin.Arrival, "Ten to midnight the evening before.");
        Assert.AreEqual(Time.FromDayHourMinute(1, 0, 20), origin.Departure, "The departure is the same clock time, now after midnight.");
    }

    [TestMethod]
    public void WithoutRoundTheClockATimeDraggedBeforeMidnightIsRefused()
    {
        var plan = SimplePlan(extend: true);
        var train = MalmöToHässleholm(plan, Time.FromHourAndMinute(0, 20));
        var before = TimesOf(train);
        var origin = train.CallsInRunOrder[0];

        Assert.IsNull(plan.ShiftCallTime(origin, CallTimeKind.Arrival, -(int)origin.Arrival.Value.TotalMinutes - 10));

        AssertMoved(before, train, (_, _) => 0);
    }

    [TestMethod]
    public void ADragOutsideTheOperatingWindowIsRefusedAndChangesNothing()
    {
        var plan = SimplePlan();
        var train = MalmöToHässleholm(plan);
        var before = TimesOf(train);
        var pastTheEnd = (int)(plan.Timetable.Settings.General.EndTime - train.CallsInRunOrder[^1].Departure.Value).TotalMinutes + 15;

        Assert.IsNull(plan.ShiftCallTime(train.CallsInRunOrder[1], CallTimeKind.Departure, pastTheEnd));

        AssertMoved(before, train, (_, _) => 0);
    }

    [TestMethod]
    public void ADragOutsideTheOperatingWindowWidensItWhenPlanTimesExtendAutomatically()
    {
        var plan = SimplePlan(extend: true);
        var train = MalmöToHässleholm(plan);
        var pastTheEnd = (int)(plan.Timetable.Settings.General.EndTime - train.CallsInRunOrder[^1].Departure.Value).TotalMinutes + 15;

        Assert.IsNotNull(plan.ShiftCallTime(train.CallsInRunOrder[1], CallTimeKind.Departure, pastTheEnd));

        Assert.AreEqual(train.DriverEndTime.Value, plan.Timetable.Settings.General.EndTime, "The window now ends where the train does.");
    }

    [TestMethod]
    public void ThePreviewWhileDraggingIsWhatReleasingWrites()
    {
        var plan = SimplePlan();
        var train = MalmöToHässleholm(plan);
        var call = train.CallsInRunOrder[2];

        var preview = call.TimesAfterShift(CallTimeKind.Arrival, -6).Select(t => (t.Arrival, t.Departure)).ToArray();
        plan.ShiftCallTime(call, CallTimeKind.Arrival, -6);

        Assert.AreSequenceEqual(preview, TimesOf(train));
    }

    [TestMethod]
    public void KeptTimesWrittenBackUndoADrag()
    {
        var plan = SimplePlan();
        var train = MalmöToHässleholm(plan);
        var before = TimesOf(train);
        var kept = train.CaptureTimes();
        plan.ShiftCallTime(train.CallsInRunOrder[1], CallTimeKind.Departure, 12);

        Assert.IsTrue(plan.RestoreTimes(kept));

        AssertMoved(before, train, (_, _) => 0);
    }

    [TestMethod]
    public void KeptTimesOfATrainNoLongerInThePlanAreNotWritten()
    {
        var plan = SimplePlan();
        var train = MalmöToHässleholm(plan);
        var kept = train.CaptureTimes();
        plan.ShiftCallTime(train.CallsInRunOrder[1], CallTimeKind.Departure, 12);
        var after = TimesOf(train);
        plan.Timetable.Trains.Remove(train);

        Assert.IsFalse(plan.RestoreTimes(kept));

        AssertMoved(after, train, (_, _) => 0);
    }

    [TestMethod]
    public void ADragIsKeptUnderTwelveHoursSoThePreviewIsWhatIsSaved()
    {
        var plan = SimplePlan(roundTheClock: true);
        var train = MalmöToHässleholm(plan);
        var call = train.CallsInRunOrder[1];

        var preview = call.TimesAfterShift(CallTimeKind.Departure, 20 * 60).Select(t => (t.Arrival, t.Departure)).ToArray();
        plan.ShiftCallTime(call, CallTimeKind.Departure, 20 * 60);

        Assert.AreSequenceEqual(preview, TimesOf(train));
        Assert.AreEqual(StationCallExtensionsForTimeShift.MaxShiftMinutes, call.ClampTimeShift(CallTimeKind.Departure, 20 * 60));
    }

    [TestMethod]
    public void KeptTimesAreStillTheTrainsOnlyUntilItIsChangedAgain()
    {
        var plan = SimplePlan();
        var train = MalmöToHässleholm(plan);
        plan.ShiftCallTime(train.CallsInRunOrder[1], CallTimeKind.Departure, 5);
        var after = train.CaptureTimes();
        Assert.IsTrue(train.HasTimes(after));

        plan.SetDeparture(train.CallsInRunOrder[2], train.CallsInRunOrder[2].Departure.AddMinutes(1));

        Assert.IsFalse(train.HasTimes(after));
    }
}
