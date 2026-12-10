using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Tellurian.Trains.Planning.App.Translations;
using Tellurian.Trains.Planning.Components.Pages;
using Tellurian.Trains.Planning.Components.Scheduling;
using Tellurian.Trains.Planning.Components.Services;
using Tellurian.Trains.Planning.Timetables;

namespace Tellurian.Trains.Planning.Components.Tests;

/// <summary>
/// Dragging the times of the selected train in the graphical timetable: the handles drawn for it, what a drag
/// along the time axis means, and undoing the edit. Line Alpha — Beta with train 101 (08:00–08:30) and train 102
/// (09:00–09:30), each standing one minute at both ends.
/// </summary>
[TestClass]
public sealed class TimeHandleTests
{
    private const int FirstTrainId = GraphInteractionFixture.FirstTrainId;
    private const int SecondTrainId = GraphInteractionFixture.SecondTrainId;

    [TestMethod]
    public async Task OnlyTheSelectedTrainHasHandlesOneAtEachArrivalAndDeparture()
    {
        await using var context = GraphInteractionFixture.NewContext(GraphInteractionFixture.CreatePlan());

        var graph = RenderGraph(context, GraphInteractionFixture.CreateGraph(context), FirstTrainId);

        var handles = graph.FindAll("g.time-handles rect.handle");
        Assert.HasCount(4, handles, "Two calls, an arrival and a departure each, including the start and end of duty.");
        Assert.AreEqual($"{FirstTrainId}", graph.Find("g.time-handles").GetAttribute("data-train-id"));
        Assert.HasCount(2, graph.FindAll("rect.handle.arrival"));
        Assert.HasCount(2, graph.FindAll("rect.handle.departure"));
    }

    [TestMethod]
    public async Task NoHandlesWithoutASelectionWithoutAListenerOrOnPaper()
    {
        await using var context = GraphInteractionFixture.NewContext(GraphInteractionFixture.CreatePlan());

        var unselected = RenderGraph(context, GraphInteractionFixture.CreateGraph(context), null);
        var withoutListener = context.Render<GraphicalScheduleEditor>(parameters => parameters
            .Add(p => p.Schedule, GraphInteractionFixture.CreateGraph(context))
            .Add(p => p.SelectedTrainId, FirstTrainId)
            .Add(p => p.OnTrainClicked, (int? _) => { }));
        var printed = context.Render<GraphicalScheduleEditor>(parameters => parameters
            .Add(p => p.Schedule, GraphInteractionFixture.CreateGraph(context))
            .Add(p => p.UnitsPerMillimetre, 100)
            .Add(p => p.SelectedTrainId, FirstTrainId)
            .Add(p => p.OnTrainClicked, (int? _) => { })
            .Add(p => p.OnCallTimeShifted, (CallTimeShift _) => { }));

        Assert.IsEmpty(unselected.FindAll("rect.handle"));
        Assert.IsEmpty(withoutListener.FindAll("rect.handle"));
        Assert.IsEmpty(printed.FindAll("rect.handle"));
    }

    [TestMethod]
    public async Task OnlyTimesInsideTheVisibleWindowHaveHandles()
    {
        await using var context = GraphInteractionFixture.NewContext(GraphInteractionFixture.CreatePlan());
        var timetable = context.Services.GetRequiredService<ScheduleStateService>().Timetable!;
        var graph = new GraphSchedule(timetable.TimetableStretches.Single(), timetable, window: (TimeSpan.FromHours(7), TimeSpan.FromMinutes(8 * 60 + 15)));

        var rendered = RenderGraph(context, graph, FirstTrainId);

        Assert.HasCount(2, rendered.FindAll("rect.handle"), "Only the start of duty and the departure at Alpha lie before 08:15.");
    }

    [TestMethod]
    public void AnArrivalHandleEndsAtItsTimeAndADepartureHandleStartsAtIt()
    {
        var graph = new GraphSchedule(GraphInteractionFixture.CreatePlan().Timetable.TimetableStretches.Single(), GraphInteractionFixture.CreatePlan().Timetable);
        var point = new Offset(200, 100);
        var size = GraphScheduleExtensionsForTimeHandles.HandleSize;

        Assert.AreEqual(new HandleBox(200 - size, 100 - (size / 2), size), graph.HandleBoxAt(CallTimeKind.Arrival, point));
        Assert.AreEqual(new HandleBox(200, 100 - (size / 2), size), graph.HandleBoxAt(CallTimeKind.Departure, point));
    }

    [TestMethod]
    public void ADragCountsWholeMinutesAlongTheTimeAxisOnly()
    {
        var timetable = GraphInteractionFixture.CreatePlan().Timetable;
        var graph = new GraphSchedule(timetable.TimetableStretches.Single(), timetable);
        var departure = graph.TimeHandles(timetable.Trains.Single(t => t.Id == FirstTrainId)).First(h => h.Kind == CallTimeKind.Departure);
        var drag = new TimeHandleDrag(graph, departure);
        var minute = graph.GraphSettings.MinuteSpacing;

        Assert.IsTrue(drag.MoveTo((5 * minute) + 0.4, 300));
        Assert.AreEqual(5, drag.Minutes, "Movement across the time axis does not count.");
        Assert.AreEqual("08:05", drag.TimeText);
        Assert.AreEqual(graph.AlongTimeAxis(departure.Point, 5), drag.Point);
        Assert.IsFalse(drag.MoveTo((5 * minute) - 0.4, 0), "Still the same minute.");
        Assert.IsTrue(drag.MoveTo(-20 * minute, 0));
        Assert.AreEqual(-1, drag.Minutes, "The departure stops at the arrival a minute before it.");
    }

    [TestMethod]
    public void InAVerticalGraphTheTimeAxisRunsDownwards()
    {
        var timetable = GraphInteractionFixture.CreatePlan().Timetable;
        var settings = GraphSettings.Default with { AxisDirection = TimeAxisDirection.Vertical };
        var graph = new GraphSchedule(timetable.TimetableStretches.Single(), timetable, settings);
        var arrival = graph.TimeHandles(timetable.Trains.Single(t => t.Id == FirstTrainId)).Last(h => h.Kind == CallTimeKind.Arrival);
        var drag = new TimeHandleDrag(graph, arrival);

        drag.MoveTo(500, -3 * settings.MinuteSpacing);

        Assert.AreEqual(-3, drag.Minutes);
        Assert.AreEqual(arrival.Point with { Y = arrival.Point.Y - (3 * settings.MinuteSpacing) }, drag.Point);
    }

    [TestMethod]
    public void TheTimeShownWhileDraggingPastMidnightIsAClockTime()
    {
        var timetable = GraphInteractionFixture.CreatePlan(firstDeparture: Time.FromHourAndMinute(23, 50)).Timetable;
        var graph = new GraphSchedule(timetable.TimetableStretches.Single(), timetable);
        var departure = graph.TimeHandles(timetable.Trains.Single(t => t.Id == FirstTrainId)).Last(h => h.Kind == CallTimeKind.Departure);
        var drag = new TimeHandleDrag(graph, departure);

        drag.MoveTo(10 * graph.GraphSettings.MinuteSpacing, 0);

        Assert.AreEqual("00:31", drag.TimeText, "The end of duty 00:21 moved ten minutes on.");
    }

    [TestMethod]
    public async Task ReleasingAHandleReportsTheShiftAndEscCancelsIt()
    {
        await using var context = GraphInteractionFixture.NewContext(GraphInteractionFixture.CreatePlan());
        List<CallTimeShift> shifts = [];
        var graph = context.Render<GraphicalScheduleEditor>(parameters => parameters
            .Add(p => p.Schedule, GraphInteractionFixture.CreateGraph(context))
            .Add(p => p.SelectedTrainId, FirstTrainId)
            .Add(p => p.OnTrainClicked, (int? _) => { })
            .Add(p => p.OnCallTimeShifted, (CallTimeShift shift) => shifts.Add(shift)));
        var layer = graph.FindComponent<TimeHandleLayer>();
        var minute = layer.Instance.Schedule.GraphSettings.MinuteSpacing;

        await graph.Find("rect.handle.departure").PointerDownAsync(new PointerEventArgs { Button = 0 });
        var first = layer.Instance.DragToken;
        await layer.InvokeAsync(() => layer.Instance.OnDragMove(first, 4 * minute, 0));
        Assert.HasCount(1, graph.FindAll("g.ghost"), "The changed line is drawn while dragging.");
        Assert.AreEqual("08:04", graph.Find("text.drag-time").TextContent);
        await layer.InvokeAsync(() => layer.Instance.OnDragEnd(first, 4 * minute, 0));

        await graph.Find("rect.handle.departure").PointerDownAsync(new PointerEventArgs { Button = 0 });
        var second = layer.Instance.DragToken;
        await layer.InvokeAsync(() => layer.Instance.OnDragMove(second, 9 * minute, 0));
        await layer.InvokeAsync(() => layer.Instance.OnDragCancel(first));
        Assert.HasCount(1, graph.FindAll("g.ghost"), "A report about the drag before is ignored.");
        await layer.InvokeAsync(() => layer.Instance.OnDragKey(second, "Escape"));
        await layer.InvokeAsync(() => layer.Instance.OnDragEnd(second, 9 * minute, 0));

        var shift = shifts.Single();
        Assert.AreEqual(CallTimeKind.Departure, shift.Kind);
        Assert.AreEqual(4, shift.Minutes);
        Assert.IsEmpty(graph.FindAll("g.ghost, text.drag-time"));
    }

    [TestMethod]
    public void TheHistoryKeepsTheLatestTenEdits()
    {
        var plan = GraphInteractionFixture.CreatePlan();
        var undo = new GraphUndoService();
        var train = plan.Timetable.Trains.First();

        for (var i = 0; i < GraphUndoService.Capacity + 3; i++) undo.Record(Edit($"{i}", train, train.CaptureTimes()));

        var undone = 0;
        while (undo.Undo(plan) == GraphUndoOutcome.Undone) undone++;
        Assert.AreEqual(GraphUndoService.Capacity, undone);
    }

    [TestMethod]
    public void UndoWritesBackTheTimesAndSkipsEditsOfTrainsThatAreGone()
    {
        var plan = GraphInteractionFixture.CreatePlan();
        var undo = new GraphUndoService();
        var first = plan.Timetable.Trains.Single(t => t.Id == FirstTrainId);
        var second = plan.Timetable.Trains.Single(t => t.Id == SecondTrainId);
        var firstDeparture = first.CallsInRunOrder[0].Departure;
        var before = first.CaptureTimes();
        plan.ShiftCallTime(first.CallsInRunOrder[0], CallTimeKind.Departure, 5);
        undo.Record(Edit("first", first, before));
        undo.Record(Edit("second", second, second.CaptureTimes()));
        plan.Timetable.Trains.Remove(second);

        Assert.AreEqual(GraphUndoOutcome.Undone, undo.Undo(plan));

        Assert.AreEqual(firstDeparture, first.CallsInRunOrder[0].Departure);
        Assert.IsFalse(undo.CanUndo);
        Assert.AreEqual(GraphUndoOutcome.NothingToUndo, undo.Undo(plan));
    }

    [TestMethod]
    public void AnEditOfATrainChangedAgainSinceIsDroppedInsteadOfUndone()
    {
        var plan = GraphInteractionFixture.CreatePlan();
        plan.Timetable.Settings.General.AllowPlanTimeExtend = true;
        var undo = new GraphUndoService();
        var train = plan.Timetable.Trains.Single(t => t.Id == FirstTrainId);
        var origin = train.CallsInRunOrder[0];
        var before = train.CaptureTimes();
        plan.ShiftCallTime(origin, CallTimeKind.Departure, 5);
        undo.Record(Edit("drag", train, before));
        plan.SetDeparture(origin, origin.Departure.AddMinutes(3));
        var changed = origin.Departure;

        Assert.AreEqual(GraphUndoOutcome.ChangedSince, undo.Undo(plan));

        Assert.AreEqual(changed, origin.Departure, "The later change is kept.");
        Assert.IsFalse(undo.CanUndo, "The edit is dropped.");
    }

    [TestMethod]
    public void AnEditOfATrainMovedSinceIsDroppedInsteadOfUndone()
    {
        var plan = GraphInteractionFixture.CreatePlan();
        var undo = new GraphUndoService();
        var train = plan.Timetable.Trains.Single(t => t.Id == FirstTrainId);
        var before = train.CaptureTimes();
        plan.ShiftCallTime(train.CallsInRunOrder[^1], CallTimeKind.Departure, 5);
        undo.Record(Edit("drag", train, before));
        Assert.IsNotNull(plan.Move(train, 10));
        var moved = train.CaptureTimes();

        Assert.AreEqual(GraphUndoOutcome.ChangedSince, undo.Undo(plan));

        Assert.IsTrue(train.HasTimes(moved), "The move is kept.");
    }

    [TestMethod]
    public async Task TheHistoryIsClearedWhenThePlanIsReplacedAndForgetsTrainsThatAreGone()
    {
        var plan = GraphInteractionFixture.CreatePlan();
        await using var context = GraphInteractionFixture.NewContext(plan);
        var state = context.Services.GetRequiredService<ScheduleStateService>();
        var undo = context.Services.GetRequiredService<IGraphUndoService>();

        var first = plan.Timetable.Trains.Single(t => t.Id == FirstTrainId);
        var second = plan.Timetable.Trains.Single(t => t.Id == SecondTrainId);
        undo.Record(Edit("first", first, first.CaptureTimes()));
        undo.Record(Edit("second", second, second.CaptureTimes()));
        plan.Timetable.Trains.Remove(plan.Timetable.Trains.Single(t => t.Id == SecondTrainId));
        state.NotifyChanged();
        Assert.IsNotNull(undo.Next);
        Assert.AreEqual("first", undo.Next.Arguments[0], "The edit of the train that is gone is forgotten.");

        state.Schedule = GraphInteractionFixture.CreatePlan();
        Assert.IsFalse(undo.CanUndo);
    }

    [TestMethod]
    public async Task TheUndoButtonIsDisabledUntilThereIsAnEditAndNamesIt()
    {
        var plan = GraphInteractionFixture.CreatePlan();
        await using var context = GraphInteractionFixture.NewContext(plan);
        var tab = context.Render<GraphicalTimetableTab>();
        var button = () => tab.Find(".graph-toolbar button.undo");
        Assert.IsTrue(button().HasAttribute("disabled"));
        Assert.AreEqual("UndoNothing", button().GetAttribute("title"));

        var graph = tab.FindComponent<TimeHandleLayer>();
        await tab.InvokeAsync(() => graph.Instance.OnShifted.InvokeAsync(
            new CallTimeShift(plan.Timetable.Trains.Single(t => t.Id == FirstTrainId).CallsInRunOrder[0], CallTimeKind.Departure, 5)));

        Assert.IsFalse(button().HasAttribute("disabled"));
        Assert.AreEqual("UndoDeparture", button().GetAttribute("title"), "The translator here answers with the key.");
        await button().ClickAsync(new MouseEventArgs());
        Assert.IsTrue(button().HasAttribute("disabled"));
        Assert.AreEqual(Time.FromHourAndMinute(8, 0), plan.Timetable.Trains.Single(t => t.Id == FirstTrainId).CallsInRunOrder[0].Departure);
    }

    [TestMethod]
    public async Task CtrlZUndoesTheLatestGraphEdit()
    {
        var plan = GraphInteractionFixture.CreatePlan();
        await using var context = GraphInteractionFixture.NewContext(plan);
        var tab = context.Render<GraphicalTimetableTab>();
        var origin = plan.Timetable.Trains.Single(t => t.Id == FirstTrainId).CallsInRunOrder[0];
        var graph = tab.FindComponent<TimeHandleLayer>();
        await tab.InvokeAsync(() => graph.Instance.OnShifted.InvokeAsync(new CallTimeShift(origin, CallTimeKind.Departure, 5)));
        Assert.AreEqual(Time.FromHourAndMinute(8, 5), origin.Departure);

        await tab.Find(".graph-area").KeyDownAsync(new KeyboardEventArgs { Key = "z", CtrlKey = true });

        Assert.AreEqual(Time.FromHourAndMinute(8, 0), origin.Departure);
    }

    // An edit of the train just made: its times before, and its times as they are now.
    private static GraphEdit Edit(string name, Train train, TrainTimes before) => new("UndoDeparture", [name, "Alpha"], [before], [train.CaptureTimes()]);

    private static IRenderedComponent<GraphicalScheduleEditor> RenderGraph(BunitContext context, GraphSchedule graph, int? selectedTrainId) =>
        context.Render<GraphicalScheduleEditor>(parameters => parameters
            .Add(p => p.Schedule, graph)
            .Add(p => p.SelectedTrainId, selectedTrainId)
            .Add(p => p.OnTrainClicked, (int? _) => { })
            .Add(p => p.OnCallTimeShifted, (CallTimeShift _) => { }));
}
