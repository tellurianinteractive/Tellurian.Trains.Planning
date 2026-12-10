using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Tellurian.Trains.Planning.Components.Pages;
using Tellurian.Trains.Planning.Components.Scheduling;
using Tellurian.Trains.Planning.Components.Services;
using Tellurian.Trains.Planning.Timetables;

namespace Tellurian.Trains.Planning.Components.Tests;

/// <summary>
/// Moving the selected train in the graphical timetable by dragging its line: what a drag along the time axis means,
/// when the line can be dragged at all, and the move written to the plan, refused or undone. See
/// <see cref="GraphInteractionFixture"/> for the plan.
/// </summary>
[TestClass]
public sealed class TrainMoveTests
{
    private const int FirstTrainId = GraphInteractionFixture.FirstTrainId;

    [TestMethod]
    public void ADragCountsWholeMinutesAlongTheTimeAxisAndShowsTheNewStart()
    {
        var timetable = GraphInteractionFixture.CreatePlan().Timetable;
        var graph = new GraphSchedule(timetable.TimetableStretches.Single(), timetable);
        var train = timetable.Trains.Single(t => t.Id == FirstTrainId);
        var drag = new TrainMoveDrag(graph, train, new Offset(300, 100));
        var minute = graph.GraphSettings.MinuteSpacing;

        Assert.IsTrue(drag.MoveTo((12 * minute) + 0.4, 25));
        Assert.AreEqual(12, drag.Minutes, "Movement across the time axis does not count.");
        Assert.AreEqual("08:12", drag.TimeText);
        Assert.AreSequenceEqual(graph.LinesOf(train.TimesAfterMove(12)), drag.Lines);
        Assert.AreEqual(new Offset(300 + (int)Math.Round((12 * minute) + 0.4), 125), drag.PointerAt, "The time follows the pointer.");
        Assert.IsTrue(drag.MoveTo(-30 * minute, 0));
        Assert.AreEqual(-30, drag.Minutes, "Unlike a single time, the whole train has nothing to stop it.");
        Assert.AreEqual("07:30", drag.TimeText);
        drag.MoveTo(0, 0);
        Assert.IsEmpty(drag.Lines, "Back where it was, nothing is drawn over the train.");
    }

    [TestMethod]
    public void InAVerticalGraphTheTrainMovesDownwards()
    {
        var timetable = GraphInteractionFixture.CreatePlan().Timetable;
        var settings = GraphSettings.Default with { AxisDirection = TimeAxisDirection.Vertical };
        var graph = new GraphSchedule(timetable.TimetableStretches.Single(), timetable, settings);
        var drag = new TrainMoveDrag(graph, timetable.Trains.Single(t => t.Id == FirstTrainId), default);

        drag.MoveTo(500, 4 * settings.MinuteSpacing);

        Assert.AreEqual(4, drag.Minutes);
        Assert.AreEqual(settings.MinuteSpacing / 2.0, TrainMoveDrag.Threshold(graph), "A press must move half a minute to become a drag.");
    }

    [TestMethod]
    public async Task OnlyTheSelectedTrainOnScreenWithAListenerCanBeDragged()
    {
        await using var context = GraphInteractionFixture.NewContext(GraphInteractionFixture.CreatePlan());

        var selected = RenderGraph(context, FirstTrainId);
        var unselected = RenderGraph(context, null);
        var withoutListener = context.Render<GraphicalScheduleEditor>(parameters => parameters
            .Add(p => p.Schedule, GraphInteractionFixture.CreateGraph(context))
            .Add(p => p.SelectedTrainId, FirstTrainId)
            .Add(p => p.OnTrainClicked, (int? _) => { }));
        var printed = context.Render<GraphicalScheduleEditor>(parameters => parameters
            .Add(p => p.Schedule, GraphInteractionFixture.CreateGraph(context))
            .Add(p => p.UnitsPerMillimetre, 100)
            .Add(p => p.SelectedTrainId, FirstTrainId)
            .Add(p => p.OnTrainClicked, (int? _) => { })
            .Add(p => p.OnTrainMoved, (TrainMove _) => { }));

        Assert.AreEqual($"{FirstTrainId}", selected.Find("g.train-move").GetAttribute("data-train-id"));
        Assert.HasCount(1, selected.FindAll("path.move-hit"));
        Assert.IsEmpty(unselected.FindAll("path.move-hit"));
        Assert.IsEmpty(withoutListener.FindAll("path.move-hit"));
        Assert.IsEmpty(printed.FindAll("path.move-hit"));
    }

    [TestMethod]
    public async Task ReleasingTheLineReportsTheMoveAndEscOrAShortPressCancelsIt()
    {
        await using var context = GraphInteractionFixture.NewContext(GraphInteractionFixture.CreatePlan());
        List<TrainMove> moves = [];
        var graph = context.Render<GraphicalScheduleEditor>(parameters => parameters
            .Add(p => p.Schedule, GraphInteractionFixture.CreateGraph(context))
            .Add(p => p.SelectedTrainId, FirstTrainId)
            .Add(p => p.OnTrainClicked, (int? _) => { })
            .Add(p => p.OnTrainMoved, (TrainMove move) => moves.Add(move)));
        var layer = graph.FindComponent<TrainMoveLayer>();
        var minute = layer.Instance.Schedule.GraphSettings.MinuteSpacing;

        await graph.Find("path.move-hit").PointerDownAsync(new PointerEventArgs { Button = 0 });
        var first = layer.Instance.DragToken;
        await layer.InvokeAsync(() => layer.Instance.OnDragMove(first, 6 * minute, 0));
        Assert.HasCount(1, graph.FindAll("g.train-move g.ghost"), "The moved train is drawn while dragging.");
        Assert.AreEqual("08:06", graph.Find("g.train-move text.drag-time").TextContent);
        await layer.InvokeAsync(() => layer.Instance.OnDragEnd(first, 6 * minute, 0));

        await graph.Find("path.move-hit").PointerDownAsync(new PointerEventArgs { Button = 0 });
        var second = layer.Instance.DragToken;
        await layer.InvokeAsync(() => layer.Instance.OnDragMove(second, 9 * minute, 0));
        await layer.InvokeAsync(() => layer.Instance.OnDragKey(second, "Escape"));
        await layer.InvokeAsync(() => layer.Instance.OnDragEnd(second, 9 * minute, 0));

        await graph.Find("path.move-hit").PointerDownAsync(new PointerEventArgs { Button = 0 });
        var third = layer.Instance.DragToken;
        await layer.InvokeAsync(() => layer.Instance.OnDragCancel(third));
        await layer.InvokeAsync(() => layer.Instance.OnDragEnd(third, 9 * minute, 0));

        var move = moves.Single();
        Assert.AreEqual(FirstTrainId, move.Train.Id);
        Assert.AreEqual(6, move.Minutes);
        Assert.IsEmpty(graph.FindAll("g.ghost, text.drag-time"));
    }

    [TestMethod]
    public async Task AMoveIsSavedAndCanBeUndone()
    {
        var plan = GraphInteractionFixture.CreatePlan();
        await using var context = GraphInteractionFixture.NewContext(plan);
        var tab = context.Render<GraphicalTimetableTab>();
        var train = plan.Timetable.Trains.Single(t => t.Id == FirstTrainId);
        var layer = tab.FindComponent<TrainMoveLayer>();

        await tab.InvokeAsync(() => layer.Instance.OnMoved.InvokeAsync(new TrainMove(train, 15)));

        Assert.AreEqual(Time.FromHourAndMinute(8, 15), train.CallsInRunOrder[0].Departure);
        Assert.AreEqual(Time.FromHourAndMinute(8, 46), train.CallsInRunOrder[^1].Departure, "Every time moves, the end of duty too.");
        Assert.AreEqual("UndoMove", tab.Find(".graph-toolbar button.undo").GetAttribute("title"), "The translator here answers with the key.");
        await tab.Find(".graph-toolbar button.undo").ClickAsync(new MouseEventArgs());
        Assert.AreEqual(Time.FromHourAndMinute(8, 0), train.CallsInRunOrder[0].Departure);
    }

    [TestMethod]
    public async Task AMoveOutsideThePlanTimesIsRefused()
    {
        var plan = GraphInteractionFixture.CreatePlan();
        await using var context = GraphInteractionFixture.NewContext(plan);
        var tab = context.Render<GraphicalTimetableTab>();
        var train = plan.Timetable.Trains.Single(t => t.Id == FirstTrainId);
        var layer = tab.FindComponent<TrainMoveLayer>();

        await tab.InvokeAsync(() => layer.Instance.OnMoved.InvokeAsync(new TrainMove(train, -3 * 60)));

        Assert.AreEqual(Time.FromHourAndMinute(8, 0), train.CallsInRunOrder[0].Departure, "07:59 moved three hours earlier starts before 06:00.");
        Assert.AreEqual("GraphTimeShiftRefused", tab.Find("p.error").TextContent);
        Assert.IsFalse(context.Services.GetRequiredService<IGraphUndoService>().CanUndo);
    }

    [TestMethod]
    public async Task AMoveOfATrainNoLongerInThePlanChangesNothing()
    {
        var plan = GraphInteractionFixture.CreatePlan();
        await using var context = GraphInteractionFixture.NewContext(plan);
        var tab = context.Render<GraphicalTimetableTab>();
        var layer = tab.FindComponent<TrainMoveLayer>();
        // A train removed while it was dragged, in another window say: an equal train that is not the one in the plan.
        var stale = new Train(FirstTrainId, plan.Timetable.TrainCategories.First(), 101);
        _ = stale.Add(new StationCall(901, plan.Timetable.Trains.First().Calls.First().Track, Time.FromHourAndMinute(8, 0), Time.FromHourAndMinute(8, 1)));
        var before = plan.Timetable.Trains.Select(t => t.CallsInRunOrder[0].Departure).ToList();

        await tab.InvokeAsync(() => layer.Instance.OnMoved.InvokeAsync(new TrainMove(stale, 15)));

        Assert.AreSequenceEqual(before, plan.Timetable.Trains.Select(t => t.CallsInRunOrder[0].Departure).ToList());
        Assert.AreEqual(Time.FromHourAndMinute(8, 0), stale.Calls[0].Arrival, "The train outside the plan is not moved either.");
        Assert.IsFalse(context.Services.GetRequiredService<IGraphUndoService>().CanUndo);
    }

    private static IRenderedComponent<GraphicalScheduleEditor> RenderGraph(BunitContext context, int? selectedTrainId) =>
        context.Render<GraphicalScheduleEditor>(parameters => parameters
            .Add(p => p.Schedule, GraphInteractionFixture.CreateGraph(context))
            .Add(p => p.SelectedTrainId, selectedTrainId)
            .Add(p => p.OnTrainClicked, (int? _) => { })
            .Add(p => p.OnTrainMoved, (TrainMove _) => { }));
}
