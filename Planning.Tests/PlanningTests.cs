namespace Tellurian.Trains.Planning.Tests;

[TestClass]
public class PlanningTests
{
    // Simple layout tests

    [TestMethod]
    public void SimpleLayoutHas5Stations()
    {
        var layout = TestLayoutFactory.CreateSimpleLayout();
        Assert.HasCount(5, layout.OperationLocations);
    }

    [TestMethod]
    public void SimpleLayoutHas4TrackStretches()
    {
        var layout = TestLayoutFactory.CreateSimpleLayout();
        Assert.HasCount(4, layout.TrackStretches);
    }

    [TestMethod]
    public void SimpleLayoutHas2TimetableStretches()
    {
        var layout = TestLayoutFactory.CreateSimpleLayout();
        Assert.HasCount(2, TestLayoutFactory.TimetableStretchesOf(layout));
    }

    // Full layout tests

    [TestMethod]
    public void LayoutHas28Locations()
    {
        var layout = TestLayoutFactory.CreateLayout();
        Assert.HasCount(28, layout.OperationLocations);
    }

    [TestMethod]
    public void LayoutHas16Stations()
    {
        var layout = TestLayoutFactory.CreateLayout();
        Assert.HasCount(16, layout.OperationLocations.OfType<Station>());
    }

    [TestMethod]
    public void LayoutHas6SignalControlledLocations()
    {
        var layout = TestLayoutFactory.CreateLayout();
        Assert.HasCount(5, layout.OperationLocations.OfType<SignalControlledLocation>());
    }

    [TestMethod]
    public void LayoutHas7OtherLocations()
    {
        var layout = TestLayoutFactory.CreateLayout();
        Assert.HasCount(7, layout.OperationLocations.OfType<OtherLocation>());
    }

    [TestMethod]
    public void LayoutHas27TrackStretches()
    {
        var layout = TestLayoutFactory.CreateLayout();
        Assert.HasCount(27, layout.TrackStretches);
    }

    [TestMethod]
    public void LayoutHas5TimetableStretches()
    {
        var layout = TestLayoutFactory.CreateLayout();
        Assert.HasCount(5, TestLayoutFactory.TimetableStretchesOf(layout));
    }
}
