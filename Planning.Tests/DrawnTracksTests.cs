using Tellurian.Trains.Models.Drawings;
using Tellurian.Trains.Models.Timetables.Json;
using Tellurian.Trains.Planning.Layouts;

namespace Tellurian.Trains.Planning.Tests;

/// <summary>Which station tracks are still to be linked in the layout drawing.</summary>
[TestClass]
public sealed class DrawnTracksTests
{
    private const int Aby = 1;
    private const int Bby = 2;

    [TestMethod]
    public void TracksNotLinkedAndTracksWithoutWayToALineAreListed()
    {
        var layout = CreateLayout();
        // Track 1 leads to the exit towards Bby and track 2 to nowhere; track 3 is not linked, and 4 is not timetabled.
        layout.TrackPlans.Add(new()
        {
            LocationId = Aby,
            Nodes = [new(1, 0, 0), new(2, 1000, 0), new(3, 0, 50), new(4, 900, 50)],
            Segments = [new(1, 1, 2) { StationTrackId = 11, Length = 1000 }, new(2, 3, 4) { StationTrackId = 12, Length = 900 }],
            Exits = [new(2, ExitSide.Right) { NeighbourId = Bby }],
        });

        var aby = layout.DrawnTracks().Single(status => status.Location.Id == Aby);

        Assert.IsTrue(aby.IsIncomplete);
        Assert.AreEqual("3", aby.NotLinked.Single().Designation);
        Assert.AreEqual("2", aby.WithoutWayToALine.Single().Designation);
        Assert.IsFalse(layout.DrawnTracks().Single(status => status.Location.Id == Bby).IsDrawn);
    }

    [TestMethod]
    public void ALayoutEnteredByHandHasNothingToLink() => Assert.IsEmpty(CreateLayout().DrawnTracks());

    [TestMethod]
    public void TheGrimslovDrawingGivesAPlanThatKeepsItsDistancesAndTracks()
    {
        var drawing = LayoutDrawingFile.ReadLayout(File.ReadAllText(Directory.GetFiles("TestData", "Grimsl*.layoutdrawing.json").Single()));

        var layout = PlanFile.Read(PlanFile.Write(PlanFactory.CreatePlan(drawing, "sv"))).Layout;

        Assert.IsTrue(layout.TrackStretches.All(stretch => stretch.Distance > 0), "every stretch is measured");
        var devsjo = layout.OperationLocations.Single(location => location.Name == "Devsjö");
        var munkerod = layout.OperationLocations.Single(location => location.Name == "Munkeröd");
        var tracks = layout.TrackPlans.Single(plan => plan.LocationId == devsjo.Id);
        int IdOf(string designation) => devsjo.Tracks.Single(track => track.Designation == designation).Id;
        Assert.IsFalse(tracks.IsReachable(IdOf("1"), munkerod.Id, trackFromLeft: 2), "track 1 leads to one track of the line only");
        Assert.IsTrue(tracks.IsReachable(IdOf("3"), munkerod.Id, trackFromLeft: 2), "track 3 leads there through a double slip");
    }

    private static Layout CreateLayout()
    {
        var layout = new Layout { Name = "Test" };
        var aby = layout.Add(new Station(Aby, "Aby", "A"));
        layout.Add(new Station(Bby, "Bby", "B"));
        foreach (var number in Enumerable.Range(1, 4))
            aby.Tracks.Add(new StationTrack(10 + number, $"{number}") { DisplayOrder = number, IsScheduled = number < 4 });
        return layout;
    }
}
