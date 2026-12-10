using Tellurian.Trains.Planning.Components.Reporting;
using Tellurian.Trains.Planning.Timetables;

namespace Tellurian.Trains.Planning.Tests;

/// <summary>
/// Covers which trains get a column in a timetable table, and so whether a stretch gets a table at all: a
/// train must show at least one departure and at least one arrival, its connection rows included. The
/// report leaves out a table without columns.
/// </summary>
[TestClass]
public sealed class TimetableTableTrainColumnTests
{
    private static readonly Time Start = Time.FromHourAndMinute(8, 0);

    private static TrainCategory Passenger => new() { Id = 1, Name = "Passenger", Prefix = "P", Content = TrainContent.Passenger, DefaultSpeed = 100 };
    private static TrainCategory Freight => new() { Id = 2, Name = "Freight", Prefix = "G", Content = TrainContent.Cargo, DefaultSpeed = 80 };

    private readonly Plan _plan = TestLayoutFactory.CreatePlan();

    private TimetableStretch MainLine => _plan.Timetable.TimetableStretches.Single(s => s.Number == "1");

    private OperationLocation Location(string signature) =>
        _plan.Layout.OperationLocations.First(l => l.Signature == signature);

    private TimetableTable Table(TimetableStretch stretch) =>
        TimetableTable.Create(stretch, _plan.Timetable.Trains, TrainGraphDirection.Upward);

    private Train Run(TrainCategory category, string from, string to, int number)
    {
        var train = _plan.Create(category, Location(from), Location(to), Start, number: number);
        Assert.IsNotNull(train, $"The {category.Name} train {from}–{to} should have been created.");
        return train;
    }

    [TestMethod]
    public void AStretchNoTrainRunsAlongHasNoColumns()
    {
        // The report leaves out a table without columns, so a stretch with no trains is not printed.
        Run(Passenger, "Lys", "M", 2);
        var tosselillaLine = _plan.Timetable.TimetableStretches.Single(s => s.Number == "2");

        foreach (var direction in new[] { TrainGraphDirection.Upward, TrainGraphDirection.Downward })
            Assert.IsEmpty(TimetableTable.Create(tosselillaLine, _plan.Timetable.Trains, direction).Columns);
    }

    [TestMethod]
    public void ATrainOnlySharingASectionWithTheStretchStillShowsThroughItsConnectionRows()
    {
        // Munkeröd–Växjö begins with the main line's section Munkeröd–Kyrkeby Östra. The train departs
        // Lysekil and arrives at Malmö in the connection rows, so it is in the table.
        Run(Passenger, "Lys", "M", 2);
        var coastLine = _plan.Timetable.TimetableStretches.Single(s => s.Number == "3");

        var table = TimetableTable.Create(coastLine, _plan.Timetable.Trains, TrainGraphDirection.Upward);

        Assert.HasCount(1, table.Columns);
        Assert.Contains("Munkeröd", table.Rows.Where(r => r.Kind == TimetableRowKind.Normal).Select(r => r.StationName));
    }

    [TestMethod]
    public void ATrainShowingNoDepartureGetsNoColumn()
    {
        var train = Run(Freight, "Tsl", "M", 5001);
        // Nothing it does before it arrives at Malmö is a stop, so no departure would be printed: neither in
        // the origin connection row for Tosselilla nor at any station along the main line.
        foreach (var call in train.CallsInRunOrder.SkipLast(1))
        {
            call.IsArrival = false;
            call.IsDeparture = false;
        }

        Assert.IsEmpty(Table(MainLine).Columns);
    }

    [TestMethod]
    public void ATrainShowingNoArrivalGetsNoColumn()
    {
        var train = Run(Freight, "Lys", "Tsl", 5001);
        // Its only stop is where it starts, so no arrival would be printed, not even in the terminal
        // connection row for Tosselilla.
        foreach (var call in train.CallsInRunOrder.Skip(1))
        {
            call.IsArrival = false;
            call.IsDeparture = false;
        }

        Assert.IsEmpty(TimetableTable.Create(MainLine, _plan.Timetable.Trains, TrainGraphDirection.Upward).Columns);
    }
}
