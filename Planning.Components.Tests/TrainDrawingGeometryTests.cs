using Tellurian.Trains.Planning.Components.Scheduling;

namespace Tellurian.Trains.Planning.Components.Tests;

/// <summary>
/// The lines drawn for each train, grouped per train (<see cref="GraphSchedule.TrainDrawings"/>): how many there are
/// and where they lie, for a train running backwards along the stretch, a station appearing twice on a stretch, a run
/// past midnight, a run starting before the visible window and a run cut by the break. Horizontal time axis, so time
/// is X and the station track is Y.
/// </summary>
[TestClass]
public sealed class TrainDrawingGeometryTests
{
    private static readonly TimeSpan OneDay = TimeSpan.FromHours(24);

    [TestMethod]
    public void ATrainRunningBackwardsIsDrawnFromTheLastStationToTheFirst()
    {
        var (timetable, stations, line) = CreateLine(circular: false);
        AddTrain(timetable, 1, (stations[2], Hm(8, 0), Hm(8, 0)), (stations[1], Hm(8, 10), Hm(8, 12)), (stations[0], Hm(8, 20), Hm(8, 20)));
        var graph = new GraphSchedule(line, timetable);

        var drawing = graph.TrainDrawings.Single();

        Assert.HasCount(3, drawing.Legs.Where(l => l.IsAtStation).ToList());
        var runs = drawing.Legs.Where(l => !l.IsAtStation).Select(l => l.Pieces.Single()).ToList();
        Assert.HasCount(2, runs);
        Assert.AreEqual(Piece(graph, Hm(8, 0), 2, Hm(8, 10), 1), runs[0]);
        Assert.AreEqual(Piece(graph, Hm(8, 12), 1, Hm(8, 20), 0), runs[1]);
    }

    [TestMethod]
    public void AStationTwiceOnAStretchIsDrawnAtBothPlacesAndRunsOnlyToTheAdjacentOne()
    {
        var (timetable, stations, line) = CreateLine(circular: true); // Alpha, Beta, Gamma, Alpha
        AddTrain(timetable, 1, (stations[0], Hm(8, 0), Hm(8, 0)), (stations[1], Hm(8, 10), Hm(8, 10)));
        AddTrain(timetable, 2, (stations[2], Hm(9, 0), Hm(9, 0)), (stations[0], Hm(9, 10), Hm(9, 10)));
        var graph = new GraphSchedule(line, timetable);

        var outward = graph.TrainDrawings.Single(d => d.Train.Id == 1);
        var inward = graph.TrainDrawings.Single(d => d.Train.Id == 2);

        Assert.HasCount(3, outward.Legs.Where(l => l.IsAtStation).ToList());
        Assert.AreEqual(Piece(graph, Hm(8, 0), 0, Hm(8, 10), 1), outward.Legs.Single(l => !l.IsAtStation).Pieces.Single());
        Assert.HasCount(3, inward.Legs.Where(l => l.IsAtStation).ToList());
        Assert.AreEqual(Piece(graph, Hm(9, 0), 2, Hm(9, 10), 3), inward.Legs.Single(l => !l.IsAtStation).Pieces.Single());
    }

    [TestMethod]
    public void ARunPastMidnightIsSplitAndWrapsToTheStartOfTheAxis()
    {
        var (timetable, stations, line) = CreateLine(circular: false);
        var arrival = Time.FromDayHourMinute(1, 0, 10);
        AddTrain(timetable, 1, (stations[0], Hm(23, 40), Hm(23, 50)), (stations[1], arrival, arrival));
        var graph = new GraphSchedule(line, timetable);

        var pieces = graph.TrainDrawings.Single().Legs.Single(l => !l.IsAtStation).Pieces;

        Assert.HasCount(2, pieces);
        var middle = (graph.Y(0, 0) + graph.Y(1, 0)) / 2;
        Assert.AreEqual((new Offset(X(graph, Hm(23, 50).Value), graph.Y(0, 0)), new Offset(X(graph, OneDay), middle)), pieces[0]);
        Assert.AreEqual((new Offset(X(graph, TimeSpan.Zero), middle), new Offset(X(graph, TimeSpan.FromMinutes(10)), graph.Y(1, 0))), pieces[1]);
    }

    [TestMethod]
    public void ARunStartingBeforeTheWindowIsCutAtItsEdgeAndAStopOutsideItIsNotDrawn()
    {
        var (timetable, stations, line) = CreateLine(circular: false);
        AddTrain(timetable, 1, (stations[0], Hm(5, 40), Hm(5, 50)), (stations[1], Hm(6, 10), Hm(6, 15)));
        var graph = new GraphSchedule(line, timetable); // 06:00–20:00

        var drawing = graph.TrainDrawings.Single();

        Assert.AreEqual(stations[1].Tracks.Single(), drawing.Legs.Single(l => l.IsAtStation).FromTrack);
        var middle = (graph.Y(0, 0) + graph.Y(1, 0)) / 2;
        Assert.AreEqual((new Offset(X(graph, TimeSpan.FromHours(6)), middle), new Offset(X(graph, Hm(6, 10).Value), graph.Y(1, 0))),
            drawing.Legs.Single(l => !l.IsAtStation).Pieces.Single());
    }

    [TestMethod]
    public void TheFirstHalfCutsARunAtTheBreakAndLeavesOutATrainAfterIt()
    {
        var (timetable, stations, line) = CreateLine(circular: false);
        AddTrain(timetable, 1, (stations[0], Hm(11, 50), Hm(11, 50)), (stations[1], Hm(12, 10), Hm(12, 10)));
        AddTrain(timetable, 2, (stations[0], Hm(13, 0), Hm(13, 0)), (stations[1], Hm(13, 20), Hm(13, 20)));
        var settings = GraphSettings.Default with { BreakTime = TimeSpan.FromHours(12) };
        var graph = new GraphSchedule(line, timetable, settings, GraphHalf.First);

        var before = graph.TrainDrawings.Single(d => d.Train.Id == 1);

        var middle = (graph.Y(0, 0) + graph.Y(1, 0)) / 2;
        Assert.AreEqual((new Offset(X(graph, Hm(11, 50).Value), graph.Y(0, 0)), new Offset(X(graph, TimeSpan.FromHours(12)), middle)),
            before.Legs.Single(l => !l.IsAtStation).Pieces.Single());
        Assert.IsEmpty(graph.TrainDrawings.SingleOrDefault(d => d.Train.Id == 2)?.Legs ?? []);
    }

    private static Time Hm(int hour, int minute) => Time.FromHourAndMinute(hour, minute);

    private static int X(GraphSchedule graph, TimeSpan time) => graph.TimeOffset(time).X;

    private static (Offset Start, Offset End) Piece(GraphSchedule graph, Time from, int fromStation, Time to, int toStation) =>
        (new Offset(X(graph, from.Value), graph.Y(fromStation, 0)), new Offset(X(graph, to.Value), graph.Y(toStation, 0)));

    // Alpha —10— Beta —10— Gamma, one track each; circular adds Gamma —10— Alpha, so Alpha is first and last.
    private static (Timetable Timetable, Station[] Stations, TimetableStretch Line) CreateLine(bool circular)
    {
        var layout = new Layout { Name = "Test" };
        Station[] stations = [new(1, "Alpha", "A"), new(2, "Beta", "B"), new(3, "Gamma", "C")];
        foreach (var station in stations)
        {
            station.Add(new StationTrack(station.Id * 10, "1") { DisplayOrder = 1 });
            layout.Add(station);
        }
        var line = new TimetableStretch(1, "1");
        for (var i = 0; i < stations.Length - 1; i++) AddStretch(layout, line, i + 1, stations[i], stations[i + 1]);
        if (circular) AddStretch(layout, line, stations.Length, stations[^1], stations[0]);
        var timetable = new Timetable("Test", layout);
        timetable.Add(line);
        return (timetable, stations, line);
    }

    private static void AddStretch(Layout layout, TimetableStretch line, int id, Station from, Station to)
    {
        var stretch = new TrackStretch(id, from, to, 10, 1);
        layout.Add(stretch);
        line.AddLast(stretch);
    }

    private static void AddTrain(Timetable timetable, int id, params (Station Station, Time Arrival, Time Departure)[] calls)
    {
        var category = new TrainCategory { Id = 1, Prefix = "G", Name = "G" };
        var train = new Train(id, category, 100 + id) { Category = category };
        for (var i = 0; i < calls.Length; i++)
            _ = train.Add(new StationCall((id * 10) + i, calls[i].Station["1"], calls[i].Arrival, calls[i].Departure));
        timetable.Add(train);
    }
}
