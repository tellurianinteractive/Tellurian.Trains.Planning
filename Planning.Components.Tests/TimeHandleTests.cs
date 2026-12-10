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
    private const int FirstTrainId = 1;
    private const int SecondTrainId = 2;

    [TestMethod]
    public async Task OnlyTheSelectedTrainHasHandlesOneAtEachArrivalAndDeparture()
    {
        await using var context = NewContext(CreatePlan());

        var graph = RenderGraph(context, CreateGraph(context), FirstTrainId);

        var handles = graph.FindAll("g.time-handles rect.handle");
        Assert.HasCount(4, handles, "Two calls, an arrival and a departure each, including the start and end of duty.");
        Assert.AreEqual($"{FirstTrainId}", graph.Find("g.time-handles").GetAttribute("data-train-id"));
        Assert.HasCount(2, graph.FindAll("rect.handle.arrival"));
        Assert.HasCount(2, graph.FindAll("rect.handle.departure"));
    }

    [TestMethod]
    public async Task NoHandlesWithoutASelectionWithoutAListenerOrOnPaper()
    {
        await using var context = NewContext(CreatePlan());

        var unselected = RenderGraph(context, CreateGraph(context), null);
        var withoutListener = context.Render<GraphicalScheduleEditor>(parameters => parameters
            .Add(p => p.Schedule, CreateGraph(context))
            .Add(p => p.SelectedTrainId, FirstTrainId)
            .Add(p => p.OnTrainClicked, (int? _) => { }));
        var printed = context.Render<GraphicalScheduleEditor>(parameters => parameters
            .Add(p => p.Schedule, CreateGraph(context))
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
        await using var context = NewContext(CreatePlan());
        var timetable = context.Services.GetRequiredService<ScheduleStateService>().Timetable!;
        var graph = new GraphSchedule(timetable.TimetableStretches.Single(), timetable, window: (TimeSpan.FromHours(7), TimeSpan.FromMinutes(8 * 60 + 15)));

        var rendered = RenderGraph(context, graph, FirstTrainId);

        Assert.HasCount(2, rendered.FindAll("rect.handle"), "Only the start of duty and the departure at Alpha lie before 08:15.");
    }

    [TestMethod]
    public void AnArrivalHandleEndsAtItsTimeAndADepartureHandleStartsAtIt()
    {
        var graph = new GraphSchedule(CreatePlan().Timetable.TimetableStretches.Single(), CreatePlan().Timetable);
        var point = new Offset(200, 100);
        var size = GraphScheduleExtensionsForTimeHandles.HandleSize;

        Assert.AreEqual(new HandleBox(200 - size, 100 - (size / 2), size), graph.HandleBoxAt(CallTimeKind.Arrival, point));
        Assert.AreEqual(new HandleBox(200, 100 - (size / 2), size), graph.HandleBoxAt(CallTimeKind.Departure, point));
    }

    [TestMethod]
    public void ADragCountsWholeMinutesAlongTheTimeAxisOnly()
    {
        var timetable = CreatePlan().Timetable;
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
        var timetable = CreatePlan().Timetable;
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
        var timetable = CreatePlan(firstDeparture: Time.FromHourAndMinute(23, 50)).Timetable;
        var graph = new GraphSchedule(timetable.TimetableStretches.Single(), timetable);
        var departure = graph.TimeHandles(timetable.Trains.Single(t => t.Id == FirstTrainId)).Last(h => h.Kind == CallTimeKind.Departure);
        var drag = new TimeHandleDrag(graph, departure);

        drag.MoveTo(10 * graph.GraphSettings.MinuteSpacing, 0);

        Assert.AreEqual("00:31", drag.TimeText, "The end of duty 00:21 moved ten minutes on.");
    }

    [TestMethod]
    public async Task ReleasingAHandleReportsTheShiftAndEscCancelsIt()
    {
        await using var context = NewContext(CreatePlan());
        List<CallTimeShift> shifts = [];
        var graph = context.Render<GraphicalScheduleEditor>(parameters => parameters
            .Add(p => p.Schedule, CreateGraph(context))
            .Add(p => p.SelectedTrainId, FirstTrainId)
            .Add(p => p.OnTrainClicked, (int? _) => { })
            .Add(p => p.OnCallTimeShifted, (CallTimeShift shift) => shifts.Add(shift)));
        var layer = graph.FindComponent<TimeHandleLayer>();
        var minute = layer.Instance.Schedule.GraphSettings.MinuteSpacing;

        await graph.Find("rect.handle.departure").PointerDownAsync(new PointerEventArgs { Button = 0 });
        await layer.InvokeAsync(() => layer.Instance.OnDragMove(1, 4 * minute, 0));
        Assert.HasCount(1, graph.FindAll("g.ghost"), "The changed line is drawn while dragging.");
        Assert.AreEqual("08:04", graph.Find("text.drag-time").TextContent);
        await layer.InvokeAsync(() => layer.Instance.OnDragEnd(1, 4 * minute, 0));

        await graph.Find("rect.handle.departure").PointerDownAsync(new PointerEventArgs { Button = 0 });
        await layer.InvokeAsync(() => layer.Instance.OnDragMove(2, 9 * minute, 0));
        await layer.InvokeAsync(() => layer.Instance.OnDragCancel(1));
        Assert.HasCount(1, graph.FindAll("g.ghost"), "A report about the drag before is ignored.");
        await layer.InvokeAsync(() => layer.Instance.OnDragKey(2, "Escape"));
        await layer.InvokeAsync(() => layer.Instance.OnDragEnd(2, 9 * minute, 0));

        var shift = shifts.Single();
        Assert.AreEqual(CallTimeKind.Departure, shift.Kind);
        Assert.AreEqual(4, shift.Minutes);
        Assert.IsEmpty(graph.FindAll("g.ghost, text.drag-time"));
    }

    [TestMethod]
    public void TheHistoryKeepsTheLatestTenEdits()
    {
        var plan = CreatePlan();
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
        var plan = CreatePlan();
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
        var plan = CreatePlan();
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
        var plan = CreatePlan();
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
        var plan = CreatePlan();
        await using var context = NewContext(plan);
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

        state.Schedule = CreatePlan();
        Assert.IsFalse(undo.CanUndo);
    }

    [TestMethod]
    public async Task TheUndoButtonIsDisabledUntilThereIsAnEditAndNamesIt()
    {
        var plan = CreatePlan();
        await using var context = NewContext(plan);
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
        var plan = CreatePlan();
        await using var context = NewContext(plan);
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

    private static GraphSchedule CreateGraph(BunitContext context)
    {
        var timetable = context.Services.GetRequiredService<ScheduleStateService>().Timetable!;
        return new GraphSchedule(timetable.TimetableStretches.Single(), timetable);
    }

    private static Plan CreatePlan(Time? firstDeparture = null)
    {
        var layout = new Layout { Name = "Test" };
        var alpha = new Station(1, "Alpha", "A");
        alpha.Add(new StationTrack(11, "1") { DisplayOrder = 1 });
        var beta = new Station(2, "Beta", "B");
        beta.Add(new StationTrack(21, "1") { DisplayOrder = 1 });
        layout.Add(alpha);
        layout.Add(beta);
        var stretch = new TrackStretch(1, alpha, beta, 10, 1);
        layout.Add(stretch);
        var line = new TimetableStretch(1, "1");
        line.AddLast(stretch);

        var timetable = new Timetable("Test", layout);
        timetable.Add(line);
        timetable.Settings.General.StartTime = TimeSpan.FromHours(6);
        timetable.Settings.General.EndTime = TimeSpan.FromHours(20);
        var category = new TrainCategory { Id = 1, Prefix = "G", Name = "G" };
        timetable.TrainCategories.Add(category);
        AddTrain(timetable, category, FirstTrainId, 101, alpha, beta, firstDeparture ?? Time.FromHourAndMinute(8, 0));
        AddTrain(timetable, category, SecondTrainId, 102, alpha, beta, Time.FromHourAndMinute(9, 0));
        if (firstDeparture is not null) timetable.Settings.General.RunsOverMidnight = true;
        return Plan.Create("Test", timetable);
    }

    // The train stands a minute at both ends: the start of duty a minute before it leaves, the end a minute after it arrives.
    private static void AddTrain(Timetable timetable, TrainCategory category, int id, int number, Station from, Station to, Time departure)
    {
        var train = new Train(id, category, number) { Category = category };
        _ = train.Add(new StationCall(id * 10 + 1, from["1"], departure.AddMinutes(-1), departure));
        _ = train.Add(new StationCall(id * 10 + 2, to["1"], departure.AddMinutes(30), departure.AddMinutes(31)));
        timetable.Add(train);
    }

    // The services the graph tab and the graph inject, with a translator that answers with the resource key.
    private static BunitContext NewContext(Plan plan)
    {
        var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddLogging();
        context.Services.AddSingleton<Translator>(key => key ?? string.Empty);
        context.Services.AddSingleton<BrowserStorageService>();
        context.Services.AddSingleton<CrossWindowSyncService>();
        context.Services.AddSingleton<UiPreferenceService>();
        context.Services.AddSingleton<ITrainSelectionService, TrainSelectionService>();
        context.Services.AddSingleton<IGraphUndoService, GraphUndoService>();
        // A clock that stands still, so no debounced save or validation runs behind the test's back.
        context.Services.AddSingleton<TimeProvider>(new TestTimeProvider());
        context.Services.AddSingleton<ScheduleStateService>();
        context.Services.AddSingleton<ValidationStateService>();
        context.Services.GetRequiredService<ScheduleStateService>().Schedule = plan;
        context.Services.GetRequiredService<ITrainSelectionService>().Select(FirstTrainId);
        return context;
    }
}
