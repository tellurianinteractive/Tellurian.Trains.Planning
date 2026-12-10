using Tellurian.Trains.Planning.Components.Reporting.Dispatch;

namespace Tellurian.Trains.Planning.Components.Tests;

/// <summary>
/// The dispatch list of a train controller: a list of its own at a desk, or rows on the list of the station it sits
/// at. Juliet (manned, ☎ 10) — Bravo — Charlie — Echo, the last three unmanned and worked by the train controller
/// "Zugleiter" (☎ 12); one train down the branch and one back.
/// </summary>
[TestClass]
public sealed class TrainControllerDispatchListTests
{
    private static readonly SessionsSettings Settings = SessionsSettings.UseSessions(14);

    [TestMethod]
    public void ADeskListHasTheReportsAtTheLocationsTheControllerWorksAndAtTheJunction()
    {
        var (timetable, _, controller) = CreateBranch();

        var list = DispatchList.CreateFor(controller, timetable, Settings);

        Assert.IsNull(list.Station);
        Assert.AreEqual("Zugleiter", list.Title);
        Assert.AreEqual(12, list.PhoneNumber);
        Assert.AreEqual("Bravo, Charlie, Echo", list.TrainControllerLocations);
        Assert.IsNotEmpty(list.Rows);
        Assert.IsTrue(list.Rows.All(row => row.IsRemote));
        // The junction too: the loco drivers phone the desk there before running onto the branch and on coming off it.
        Assert.AreSequenceEqual(
            [(1, DispatchRowKind.Departure), (2, DispatchRowKind.Arrival)],
            list.Rows.Where(row => row.Call.OperationLocation.Name == "Juliet").Select(row => (row.Call.Train.Number, row.Kind)).ToArray());
        Assert.Contains(row => row.TrackText == "B 1", list.Rows);
        Assert.AreSequenceEqual(["Juliet"], list.Neighbours.Select(neighbour => neighbour.Name).ToArray());
        Assert.AreEqual(10, list.Neighbours[0].PhoneNumber);
    }

    [TestMethod]
    public void ASeatedControllersLocationsAreOnTheStationsListNamedWithTheController()
    {
        var (timetable, juliet, controller) = CreateBranch();
        Assert.IsTrue(timetable.SetStation(controller, juliet));

        var list = DispatchList.Create(juliet, timetable.Trains, Settings);

        Assert.AreEqual("Juliet", list.Title);
        Assert.AreEqual("Zugleiter: Bravo, Charlie, Echo", list.TrainControllerLocations);
        Assert.Contains(row => row.IsRemote && row.Call.OperationLocation.Name == "Charlie", list.Rows);
        Assert.IsEmpty(timetable.TrainControllersWithPrintedDispatchList);
    }

    [TestMethod]
    public void OnlyADeskControllerWorkingSomethingGetsAPrintedList()
    {
        var (timetable, _, controller) = CreateBranch();
        timetable.CreateTrainController("Idle");

        Assert.AreSequenceEqual([controller], timetable.TrainControllersWithPrintedDispatchList.ToArray());
    }

    [TestMethod]
    public void ADesksDocumentIsNamedAfterTheControllerAndCarriesItsNumber()
    {
        var (timetable, _, controller) = CreateBranch();
        var list = DispatchList.CreateFor(controller, timetable, Settings);

        Assert.AreEqual("Zugleiter.odt", StationDispatchOdt.FileNameOf(list));
        var styles = StationDispatchOdt.StylesXml(list);
        Assert.Contains("☎ 12", styles, StringComparison.Ordinal);
        Assert.Contains("Bravo, Charlie, Echo", styles, StringComparison.Ordinal);
    }

    [TestMethod]
    public void TheJunctionListNamesADeskControllerWithItsNumber()
    {
        var (timetable, juliet, _) = CreateBranch();

        var list = DispatchList.Create(juliet, timetable.Trains, Settings);

        Assert.AreSequenceEqual([new DispatchNeighbour("Zugleiter", 12)], list.Neighbours.ToArray());
        Assert.Contains("Zugleiter ☎ 12", StationDispatchOdt.StylesXml(list), StringComparison.Ordinal);
    }

    [TestMethod]
    public void ADeskControllerWithoutANumberIsLeftOutOfTheJunctionList()
    {
        var (timetable, juliet, controller) = CreateBranch();
        controller.PhoneNumber = null;

        var list = DispatchList.Create(juliet, timetable.Trains, Settings);

        Assert.IsEmpty(list.Neighbours);
    }

    [TestMethod]
    public void ADeskControllerIsOnTheJunctionListForTheSideOfItsBranch()
    {
        var (timetable, juliet, _) = CreateBranch(withMike: true);
        timetable.EnsurePlanningOf(juliet).SplitDispatchByDirection = true;

        var lists = DispatchList.CreateAll(juliet, timetable.Trains, Settings);

        Assert.HasCount(2, lists);
        var mikeSide = lists.Single(list => list.Neighbours.Any(neighbour => neighbour.Name == "Mike"));
        var branchSide = lists.Single(list => list.Neighbours.Any(neighbour => neighbour.Name == "Zugleiter"));
        Assert.AreNotSame(mikeSide, branchSide);
        Assert.AreSequenceEqual([new DispatchNeighbour("Mike", 20)], mikeSide.Neighbours.ToArray());
        Assert.AreSequenceEqual([new DispatchNeighbour("Zugleiter", 12)], branchSide.Neighbours.ToArray());
    }

    // With withMike, Mike (manned, ☎ 20) lies on the other side of Juliet, so Juliet has two directions.
    private static (Timetable Timetable, Station Juliet, TrainController Controller) CreateBranch(bool withMike = false)
    {
        var layout = new Layout { Name = "Branch" };
        var juliet = (Station)layout.Add(new Station(1, "Juliet", "J") { IsManned = true });
        var bravo = layout.Add(new Station(2, "Bravo", "B"));
        var charlie = layout.Add(new Station(3, "Charlie", "C"));
        var echo = layout.Add(new Station(4, "Echo", "E"));
        OperationLocation[] all = [juliet, bravo, charlie, echo];
        foreach (var location in all) location.Add(new StationTrack(location.Id * 10, "1"));
        for (var i = 0; i < all.Length - 1; i++) layout.Add(new TrackStretch(i + 1, all[i], all[i + 1], 10));
        Station? mike = null;
        if (withMike)
        {
            mike = (Station)layout.Add(new Station(5, "Mike", "M") { IsManned = true });
            mike.Add(new StationTrack(50, "1"));
            layout.Add(new TrackStretch(4, mike, juliet, 10));
        }

        var timetable = new Timetable("Branch", layout);
        timetable.EnsurePlanningOf(juliet).PhoneNumber = 10;
        if (mike is not null) timetable.EnsurePlanningOf(mike).PhoneNumber = 20;
        var controller = timetable.CreateTrainController("Zugleiter");
        controller.PhoneNumber = 12;
        foreach (var location in new[] { bravo, charlie, echo }) Assert.IsTrue(timetable.SetTrainController(location, controller));
        timetable.DispatchStretches = timetable.CreateDispatchStretches();
        timetable.Add(Run(1, Time.FromHourAndMinute(8, 0), juliet, bravo, charlie, echo));
        timetable.Add(Run(2, Time.FromHourAndMinute(9, 0), echo, charlie, bravo, juliet));
        return (timetable, juliet, controller);
    }

    // A train standing two minutes at every call, ten minutes apart.
    private static Train Run(int id, Time start, params OperationLocation[] locations)
    {
        var train = new Train(id, id);
        for (var i = 0; i < locations.Length; i++)
        {
            var arrival = start.AddMinutes(10 * i);
            train.Add(new StationCall(id * 10 + i, locations[i]["1"], arrival, arrival.AddMinutes(2)));
        }
        return train;
    }
}
