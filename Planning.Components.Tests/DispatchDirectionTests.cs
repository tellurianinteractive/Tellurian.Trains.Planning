using Tellurian.Trains.Planning.Components.Reporting.Dispatch;

namespace Tellurian.Trains.Planning.Components.Tests;

/// <summary>
/// Covers a station whose dispatch list is divided by direction: which list each clearance lands on.
/// </summary>
[TestClass]
public class DispatchDirectionTests
{
    private static readonly SessionsSettings Settings = SessionsSettings.UseSessions(14);

    private const string West = "Munkeröd";
    private const string Middle = "Slokärr";
    private const string East = "Stilkøbing";

    // Three manned stations in a row with one train over the whole of it, running west to east.
    private static (Timetable Timetable, Station Middle) CreateTimetable(int dwellMinutes, bool split)
    {
        var layout = new Layout { Name = "Test" };
        var west = layout.Add(NewStation(1, West, "Mkd"));
        var middle = (Station)layout.Add(NewStation(2, Middle, "Slk"));
        var east = layout.Add(NewStation(3, East, "Stk"));
        layout.Add(new TrackStretch(1, west, middle, 10));
        layout.Add(new TrackStretch(2, middle, east, 10));

        var timetable = new Timetable("Test", layout);
        timetable.EnsurePlanningOf(middle).SplitDispatchByDirection = split;
        var train = new Train(1, 1234);
        var start = Time.FromHourAndMinute(12, 00);
        train.Add(new StationCall(10, west["1"], start.AddMinutes(-60), start));
        var arrival = start.AddMinutes(10);
        var departure = arrival.AddMinutes(dwellMinutes);
        var middleCall = train.Add(new StationCall(11, middle["1"], arrival, departure));
        var end = departure.AddMinutes(20);
        var lastCall = train.Add(new StationCall(12, east["1"], end, end.AddMinutes(20)));
        middleCall.IsArrival = dwellMinutes > 0;
        middleCall.IsDeparture = dwellMinutes > 0;
        lastCall.IsArrival = true;
        timetable.Add(train);
        return (timetable, middle);
    }

    private static Station NewStation(int id, string name, string signature)
    {
        var station = new Station(id, name, signature) { IsManned = true };
        station.Add(new StationTrack(id * 10, "1"));
        return station;
    }

    [TestMethod]
    public void AStationNotDividedHasOneList()
    {
        var (timetable, middle) = CreateTimetable(3, split: false);

        var lists = DispatchList.CreateAll(middle, timetable.Trains, Settings);

        Assert.HasCount(1, lists);
        Assert.IsNull(lists[0].Direction);
    }

    [TestMethod]
    public void ADividedStationHasOneListPerDirection()
    {
        var (timetable, middle) = CreateTimetable(3, split: true);

        var lists = DispatchList.CreateAll(middle, timetable.Trains, Settings);

        Assert.HasCount(2, lists);
        Assert.AreEqual(West, lists[0].Direction);
        Assert.AreEqual(East, lists[1].Direction);
    }

    [TestMethod]
    public void AStandingTrainIsClearedInFromWhereItCameAndOutToWhereItGoes()
    {
        var (timetable, middle) = CreateTimetable(3, split: true);

        var lists = DispatchList.CreateAll(middle, timetable.Trains, Settings);

        Assert.AreEqual(DispatchRowKind.Arrival, lists[0].Rows.Single().Kind);
        Assert.AreEqual(DispatchRowKind.Departure, lists[1].Rows.Single().Kind);
    }

    [TestMethod]
    public void ATrainRunningThroughIsArrivalOnOneListAndDepartureOnTheOther()
    {
        var (timetable, middle) = CreateTimetable(0, split: true);

        var lists = DispatchList.CreateAll(middle, timetable.Trains, Settings);

        var arrival = lists[0].Rows.Single();
        var departure = lists[1].Rows.Single();
        Assert.AreEqual(DispatchRowKind.Arrival, arrival.Kind);
        Assert.AreEqual(DispatchRowKind.Departure, departure.Kind);
        Assert.AreEqual(arrival.Time, departure.Time);
        Assert.IsFalse(arrival.IsSoleRow);
        Assert.IsFalse(departure.IsSoleRow);
    }

    [TestMethod]
    public void ASplitCompactRowsArrivalTakesItsPlaceInTimeOnItsList()
    {
        var (timetable, middle) = CreateTimetable(20, split: true);
        timetable.Settings.General.DispatchListLayout = DispatchListLayout.Compact;
        var west = timetable.Layout.OperationLocations.Single(location => location.Name == West);
        var terminating = new Train(2, 2345);
        var start = Time.FromHourAndMinute(12, 00);
        terminating.Add(new StationCall(20, west["1"], start.AddMinutes(-10), start.AddMinutes(-5)));
        terminating.Add(new StationCall(21, middle["1"], start.AddMinutes(20), start.AddMinutes(25))).IsArrival = true;
        timetable.Add(terminating);

        var lists = DispatchList.CreateAll(middle, timetable.Trains, Settings);
        var pages = DispatchPaginator.BuildPages(lists, 14, new DispatchPageGeometry());

        Assert.AreSequenceEqual(["12:10 1234 Arrival", "12:20 2345 Arrival"], RowsOf(lists[0]));
        Assert.AreSequenceEqual(["12:30 1234 Departure"], RowsOf(lists[1]));
        Assert.AreEqual(start.AddMinutes(10), pages[0].FirstTime);
        Assert.AreEqual(start.AddMinutes(20), pages[0].LastTime);
    }

    private static string[] RowsOf(DispatchList list) =>
        [.. list.Rows.Select(row => $"{row.Time.HHMM()} {row.Call.Train.Number} {row.Kind}")];

    // West -> Middle -> East, plus a spur Middle -> Siding that nobody dispatches.
    private static Station CreateStationWithSpur(bool leadsAway)
    {
        var layout = new Layout { Name = "Test" };
        var west = layout.Add(NewStation(1, West, "Mkd"));
        var middle = (Station)layout.Add(NewStation(2, Middle, "Slk"));
        var east = layout.Add(NewStation(3, East, "Stk"));
        var siding = layout.Add(new IndustrialArea(4, "Siding", "Sid"));
        layout.Add(new TrackStretch(1, west, middle, 10));
        layout.Add(new TrackStretch(2, middle, east, 10));
        layout.Add(leadsAway ? new TrackStretch(3, middle, siding, 5) : new TrackStretch(3, siding, middle, 5));
        return middle;
    }

    [TestMethod]
    public void ASpurLeadingAwayJoinsTheDirectionLeadingAway()
    {
        var middle = CreateStationWithSpur(leadsAway: true);

        var directions = middle.Layout!.DispatchDirectionsAt(middle);

        Assert.HasCount(2, directions);
        Assert.Contains(l => l.Name == "Siding", directions.Single(d => d.Adjacent.Any(l => l.Name == East)).Adjacent);
    }

    [TestMethod]
    public void ASpurLeadingToTheStationJoinsTheDirectionLeadingTo()
    {
        var middle = CreateStationWithSpur(leadsAway: false);

        var directions = middle.Layout!.DispatchDirectionsAt(middle);

        Assert.HasCount(2, directions);
        Assert.Contains(l => l.Name == "Siding", directions.Single(d => d.Adjacent.Any(l => l.Name == West)).Adjacent);
    }

    [TestMethod]
    public void ASpurTheStationDispatchesItselfJoinsTheDirectionAndIsListedWithItsNumber()
    {
        var middle = CreateStationWithSpur(leadsAway: true);
        var siding = middle.Layout!.OperationLocations.Single(l => l.Name == "Siding");
        siding.ControlledBy = middle;
        var timetable = new Timetable("Test", middle.Layout);
        timetable.EnsurePlanningOf(middle).SplitDispatchByDirection = true;
        timetable.EnsurePlanningOf(siding).PhoneNumber = 42;

        var lists = DispatchList.CreateAll(middle, timetable.Trains, Settings, new Plan("Test", timetable));

        Assert.HasCount(2, lists);
        var east = lists.Single(l => l.Direction!.Contains(East, StringComparison.Ordinal));
        Assert.AreEqual("Siding", east.Neighbours.Single(n => n.PhoneNumber == 42).Name);
        Assert.DoesNotContain(n => n.PhoneNumber == 42, lists.Single(l => l != east).Neighbours);
    }

    [TestMethod]
    public void AStationAtTheEndOfTheLineHasOneListHoweverItIsSet()
    {
        var (timetable, _) = CreateTimetable(3, split: true);
        var west = (Station)timetable.Layout.OperationLocations.Single(location => location.Name == West);
        timetable.EnsurePlanningOf(west).SplitDispatchByDirection = true;

        var lists = DispatchList.CreateAll(west, timetable.Trains, Settings);

        Assert.HasCount(1, lists);
    }
}
