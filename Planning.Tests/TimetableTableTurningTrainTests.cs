using Tellurian.Trains.Models.Timetables.Json;
using Tellurian.Trains.Planning.Components.Reporting;
using Tellurian.Trains.Planning.Timetables;

namespace Tellurian.Trains.Planning.Tests;

/// <summary>
/// Covers a train that turns back on a timetable stretch, so it runs the stretch in both directions. In the
/// FFMM plan, P 212 comes from Kirkeby Sand on the branch, joins the main line at Forgrening, runs to Rubjerg
/// towards Skovborg, reverses and runs back past Forgrening to Fullerup towards Københoved, so it is in time
/// order in both directions. It belongs in the Skovborg–Københoved table, where its stops read in time
/// order, with its origin Kirkeby Sand as a connection row above.
/// </summary>
[TestClass]
public sealed class TimetableTableTurningTrainTests
{
    private static readonly string PlanFilePath = Path.Combine("Test data", "FFMM Februar 2027.json");
    private static readonly int[] TurningTrains = [212, 232, 252, 272];

    private Plan _plan = default!;

    [TestInitialize]
    public void Setup()
    {
        var file = new FileInfo(PlanFilePath);
        if (!file.Exists) Assert.Inconclusive($"Test data file not found: {file.FullName}");
        _plan = PlanFile.Read(File.ReadAllText(file.FullName));
    }

    private TimetableStretch MainLine => _plan.Timetable.TimetableStretches.Single(s => s.Number == "1");

    private TimetableTable Table(TrainGraphDirection direction) =>
        TimetableTable.Create(MainLine, _plan.Timetable.Trains, direction);

    private string Identity(int number) => _plan.Timetable.Trains.Single(t => t.Number == number).Identity;

    [TestMethod]
    public void ATrainThatTurnsBackGoesInTheTableWhereItsTimesReadInOrder()
    {
        var upward = Table(TrainGraphDirection.Upward).Columns.Select(c => c.Header).ToList();
        var downward = Table(TrainGraphDirection.Downward).Columns.Select(c => c.Header).ToList();

        foreach (var number in TurningTrains)
        {
            Assert.Contains(Identity(number), upward, $"Train {number} should be in the Skovborg–Københoved table.");
            Assert.DoesNotContain(Identity(number), downward, $"Train {number} should not be in the Københoved–Skovborg table.");
        }
    }

    [TestMethod]
    public void ATrainTurningBackTheOtherWayGoesInTheOppositeTable()
    {
        // P 215 runs the same route the other way: Fullerup to Rubjerg towards Skovborg, then back
        // to Forgrening and on to Kirkeby Sand, its terminal below the table.
        var downward = Table(TrainGraphDirection.Downward).Columns.Select(c => c.Header).ToList();
        Assert.Contains(Identity(215), downward);
    }

    [TestMethod]
    public void ItsOriginOffTheStretchIsAConnectionRowAndItsTimesReadInOrder()
    {
        var table = Table(TrainGraphDirection.Upward);
        var column = table.Columns.Select(c => c.Header).ToList().IndexOf(Identity(212));

        var origin = table.Rows.Single(r => r.Kind == TimetableRowKind.OriginConnection && r.StationName == "Kirkeby Sand");
        Assert.AreEqual("07:15", origin.Cells[column].Departure);

        var times = table.Rows
            .SelectMany(r => (string?[])[r.Cells[column].Arrival, r.Cells[column].Departure])
            .OfType<string>()
            .ToList();
        Assert.AreSequenceEqual(["07:15", "07:24", "07:34", "07:41"], times.ToArray());
    }
}
