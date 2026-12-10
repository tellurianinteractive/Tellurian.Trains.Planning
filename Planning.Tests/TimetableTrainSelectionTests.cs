using Tellurian.Trains.Planning.Components.Reporting;
using Tellurian.Trains.Planning.Timetables;

namespace Tellurian.Trains.Planning.Tests;

/// <summary>
/// Covers the choice of trains in the tabular timetable report. The trains are chosen before the tables
/// are built, so a train left out leaves nothing behind: no column, no row it alone earned, and no
/// connection row to where it alone starts or ends.
/// </summary>
[TestClass]
public sealed class TimetableTrainSelectionTests
{
    private static readonly Time Start = Time.FromHourAndMinute(8, 0);

    private static TrainCategory Passenger => new() { Id = 1, Name = "Passenger", Prefix = "P", Content = TrainContent.Passenger, DefaultSpeed = 100 };
    private static TrainCategory Freight => new() { Id = 2, Name = "Freight", Prefix = "G", Content = TrainContent.Cargo, DefaultSpeed = 80 };

    private readonly Plan _plan = TestLayoutFactory.CreatePlan();

    // Lysekil ── Göransberg ── … ── Munkeröd ── … ── Malmö; Tosselilla is on stretch 2, joining at Munkeröd.
    private TimetableStretch MainLine => _plan.Timetable.TimetableStretches.Single(s => s.Number == "1");

    private OperationLocation Location(string signature) =>
        _plan.Layout.OperationLocations.First(l => l.Signature == signature);

    private TimetableTable Table(TimetableTrainSelection selection) =>
        TimetableTable.Create(MainLine, _plan.Timetable.TimetableTrains(selection), TrainGraphDirection.Upward);

    private Train Run(TrainCategory category, string from, string to, int number)
    {
        var train = _plan.Create(category, Location(from), Location(to), Start, number: number);
        Assert.IsNotNull(train, $"The {category.Name} train {from}–{to} should have been created.");
        return train;
    }

    [TestMethod]
    public void AllTrainsIncludesEveryTrain()
    {
        Run(Passenger, "Lys", "M", 2);
        Run(Freight, "Lys", "M", 5001);

        Assert.HasCount(2, _plan.Timetable.TimetableTrains(TimetableTrainSelection.All));
    }

    [TestMethod]
    public void PassengerOnlyLeavesOutTrainsCarryingNoPassengers()
    {
        var passenger = Run(Passenger, "Lys", "M", 2);
        Run(Freight, "Lys", "M", 5001);

        Assert.AreSame(passenger, _plan.Timetable.TimetableTrains(TimetableTrainSelection.PassengerOnly).Single());
        Assert.HasCount(1, Table(TimetableTrainSelection.PassengerOnly).Columns);
    }

    [TestMethod]
    public void ARowOnlyALeftOutTrainEarnedIsGone()
    {
        // Only the freight train stops at Göransberg: a passenger train cannot without passenger exchange.
        Location("Gbg").HasPassengerExchange = false;
        Run(Passenger, "Lys", "M", 2);
        Run(Freight, "Lys", "M", 5001);

        Assert.Contains("Göransberg", RowNames(TimetableTrainSelection.All));
        Assert.DoesNotContain("Göransberg", RowNames(TimetableTrainSelection.PassengerOnly));
    }

    [TestMethod]
    public void AConnectionOnlyALeftOutTrainMadeIsGone()
    {
        Run(Passenger, "Lys", "M", 2);
        // Starts on the Tosselilla line and joins the main line at Munkeröd.
        Run(Freight, "Tsl", "M", 5001);

        Assert.Contains("Tosselilla", ConnectionNames(TimetableTrainSelection.All));
        Assert.IsEmpty(ConnectionNames(TimetableTrainSelection.PassengerOnly));
    }

    [TestMethod]
    [DataRow("passenger", TimetableTrainSelection.PassengerOnly)]
    [DataRow(" Passenger ", TimetableTrainSelection.PassengerOnly)]
    [DataRow("all", TimetableTrainSelection.All)]
    [DataRow("freight", TimetableTrainSelection.All)]
    [DataRow(null, TimetableTrainSelection.All)]
    public void TheAddressAsksForASelectionAndAnythingElseMeansAllTrains(string? value, TimetableTrainSelection expected) =>
        Assert.AreEqual(expected, TimetableTrainSelection.FromQueryValue(value));

    [TestMethod]
    public void EachSelectionReadsBackFromItsOwnValue()
    {
        foreach (var selection in Enum.GetValues<TimetableTrainSelection>())
            Assert.AreEqual(selection, TimetableTrainSelection.FromQueryValue(selection.QueryValue));
    }

    private IReadOnlyList<string> RowNames(TimetableTrainSelection selection) =>
        [.. Table(selection).Rows.Where(r => r.Kind == TimetableRowKind.Normal).Select(r => r.StationName)];

    private IReadOnlyList<string> ConnectionNames(TimetableTrainSelection selection) =>
        [.. Table(selection).Rows.Where(r => r.IsConnection).Select(r => r.StationName)];
}
