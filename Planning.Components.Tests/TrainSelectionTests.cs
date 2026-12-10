using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Tellurian.Trains.Planning.App.Translations;
using Tellurian.Trains.Planning.Components.Scheduling;
using Tellurian.Trains.Planning.Components.Services;
using Tellurian.Trains.Planning.Components.Trains;

namespace Tellurian.Trains.Planning.Components.Tests;

/// <summary>
/// Selecting a train in the graphical timetable: the shared selection, the graph drawn with the selected train on
/// top and the others toned down, no interaction in a printed graph, and the Trains tab following the selection.
/// Line Alpha — Beta with train 101 (08:00–08:30) and train 102 (09:00–09:30).
/// </summary>
[TestClass]
public sealed class TrainSelectionTests
{
    private const int FirstTrainId = 1;
    private const int SecondTrainId = 2;

    [TestMethod]
    public void SelectingRaisesTheChangeOnceAndSelectingTheSameTrainAgainDoesNot()
    {
        var selection = new TrainSelectionService();
        var changes = 0;
        selection.OnSelectionChanged += () => changes++;

        selection.Select(FirstTrainId);
        selection.Select(FirstTrainId);
        selection.Select(null);

        Assert.AreEqual(2, changes);
        Assert.IsNull(selection.SelectedTrainId);
    }

    [TestMethod]
    public void RevealWithoutATrainsTabSelectsAndKeepsTheRequestForTheNextOne()
    {
        var selection = new TrainSelectionService();

        Assert.IsFalse(selection.Reveal(SecondTrainId));

        Assert.AreEqual(SecondTrainId, selection.SelectedTrainId);
        Assert.IsTrue(selection.TakePendingReveal());
        Assert.IsFalse(selection.TakePendingReveal());
    }

    [TestMethod]
    public void RevealWithATrainsTabOpenAsksItAndKeepsNothing()
    {
        var selection = new TrainSelectionService();
        var asked = 0;
        selection.OnRevealRequested += () => asked++;

        Assert.IsTrue(selection.Reveal(FirstTrainId));

        Assert.AreEqual(1, asked);
        Assert.IsFalse(selection.TakePendingReveal());
    }

    [TestMethod]
    public void TheSelectedTrainIsDrawnLast()
    {
        var drawings = CreateGraph().TrainDrawings;

        Assert.AreSequenceEqual([FirstTrainId, SecondTrainId], drawings.InDrawingOrder(null).Select(d => d.Train.Id).ToArray());
        Assert.AreSequenceEqual([SecondTrainId, FirstTrainId], drawings.InDrawingOrder(FirstTrainId).Select(d => d.Train.Id).ToArray());
    }

    [TestMethod]
    public async Task EachTrainIsAGroupOfItsOwnInEveryLayer()
    {
        await using var context = NewContext(CreatePlan());
        var graph = RenderGraph(context, selectedTrainId: null);

        foreach (var layer in new[] { "train-lines", "train-minutes", "train-labels" })
        {
            Assert.HasCount(1, graph.FindAll($"g.{layer}[data-train-id='{FirstTrainId}']"), layer);
            Assert.HasCount(1, graph.FindAll($"g.{layer}[data-train-id='{SecondTrainId}']"), layer);
        }
        Assert.HasCount(2, graph.FindAll("path.hit"));
        Assert.IsEmpty(graph.FindAll("svg.has-selection"));
    }

    [TestMethod]
    public async Task TheSelectedTrainIsMarkedWiderAndTheGraphTonesTheOthersDown()
    {
        await using var context = NewContext(CreatePlan());
        var graph = RenderGraph(context, selectedTrainId: SecondTrainId);

        Assert.HasCount(1, graph.FindAll("svg.has-selection"));
        var selected = graph.Find("g.train-lines.selected");
        Assert.AreEqual($"{SecondTrainId}", selected.GetAttribute("data-train-id"));
        var other = graph.Find($"g.train-lines[data-train-id='{FirstTrainId}']");
        Assert.IsFalse(other.ClassList.Contains("selected"));
        var width = double.Parse(other.QuerySelector("line")!.GetAttribute("stroke-width")!, System.Globalization.CultureInfo.InvariantCulture);
        var selectedWidth = double.Parse(selected.QuerySelector("line")!.GetAttribute("stroke-width")!, System.Globalization.CultureInfo.InvariantCulture);
        Assert.AreEqual(width * 2, selectedWidth);
    }

    [TestMethod]
    public async Task ClickingATrainSelectsItAndClickingTheEmptyGraphOrEscClearsTheSelection()
    {
        await using var context = NewContext(CreatePlan());
        List<int?> clicked = [];
        int? opened = null;
        var graph = context.Render<GraphicalScheduleEditor>(parameters => parameters
            .Add(p => p.Schedule, CreateGraph())
            .Add(p => p.SelectedTrainId, FirstTrainId)
            .Add(p => p.OnTrainClicked, (int? id) => clicked.Add(id))
            .Add(p => p.OnTrainDoubleClicked, (int id) => opened = id));

        await graph.Find($"g.train-labels[data-train-id='{SecondTrainId}']").ClickAsync(new MouseEventArgs());
        await graph.Find("svg").ClickAsync(new MouseEventArgs());
        await graph.Find(".graph-container").KeyDownAsync(new KeyboardEventArgs { Key = "Escape" });
        await graph.Find($"g.train-lines[data-train-id='{FirstTrainId}']").DoubleClickAsync(new MouseEventArgs());

        Assert.AreSequenceEqual([SecondTrainId, null, null], clicked.ToArray());
        Assert.AreEqual(FirstTrainId, opened);
    }

    [TestMethod]
    public async Task APrintedGraphHasNoHandlersAndNoSelection()
    {
        await using var context = NewContext(CreatePlan());
        var graph = context.Render<GraphicalScheduleEditor>(parameters => parameters
            .Add(p => p.Schedule, CreateGraph())
            .Add(p => p.UnitsPerMillimetre, 100)
            .Add(p => p.SelectedTrainId, FirstTrainId)
            .Add(p => p.OnTrainClicked, (int? _) => { }));

        Assert.DoesNotContain("blazor:on", graph.Markup, StringComparison.Ordinal);
        Assert.IsEmpty(graph.FindAll(".selected, .train, .has-selection, path.hit"));
        Assert.HasCount(2, graph.FindAll("g.train-lines"));
    }

    [TestMethod]
    public async Task TheTrainsEditorExpandsTheSelectedTrainAndItsCategory()
    {
        var plan = CreatePlan();
        await using var context = NewContext(plan);
        context.Services.GetRequiredService<ITrainSelectionService>().Select(SecondTrainId);

        var editor = context.Render<TrainsEditor>();

        var row = editor.Find($"tr.train[data-train-id='{SecondTrainId}']");
        Assert.IsTrue(row.ClassList.Contains("expanded"));
        Assert.IsTrue(row.ClassList.Contains("selected"));
        Assert.HasCount(1, editor.FindAll("tr.detail"));
    }

    [TestMethod]
    public async Task TheTrainsEditorFollowsASelectionMadeElsewhereAndSelectsTheTrainClickedInIt()
    {
        var plan = CreatePlan();
        await using var context = NewContext(plan);
        var selection = context.Services.GetRequiredService<ITrainSelectionService>();
        var editor = context.Render<TrainsEditor>();

        selection.Select(FirstTrainId);
        editor.WaitForAssertion(() => Assert.IsTrue(editor.Find($"tr.train[data-train-id='{FirstTrainId}']").ClassList.Contains("expanded")));

        selection.Select(SecondTrainId);
        editor.WaitForAssertion(() => Assert.IsTrue(editor.Find($"tr.train[data-train-id='{SecondTrainId}']").ClassList.Contains("selected")));
        await editor.Find($"tr.train[data-train-id='{FirstTrainId}']").ClickAsync(new MouseEventArgs());

        Assert.AreEqual(FirstTrainId, selection.SelectedTrainId);
    }

    [TestMethod]
    public void LocateAsksToScrollEvenWhenTheTrainIsSelectedAlready()
    {
        var selection = new TrainSelectionService();
        selection.Select(FirstTrainId);
        var located = 0;
        selection.OnLocateRequested += () => located++;

        selection.Locate(FirstTrainId);

        Assert.AreEqual(1, located);
        Assert.AreEqual(FirstTrainId, selection.SelectedTrainId);
    }

    [TestMethod]
    public async Task TheSelectionIsClearedWhenThePlanIsReplacedOrTheTrainIsGone()
    {
        var plan = CreatePlan();
        await using var context = NewContext(plan);
        var state = context.Services.GetRequiredService<ScheduleStateService>();
        var selection = context.Services.GetRequiredService<ITrainSelectionService>();

        selection.Select(FirstTrainId);
        state.NotifyChanged();
        Assert.AreEqual(FirstTrainId, selection.SelectedTrainId, "Kept while the train is in the plan.");

        plan.Timetable.Trains.Remove(plan.Timetable.Trains.Single(t => t.Id == FirstTrainId));
        state.NotifyChanged();
        Assert.IsNull(selection.SelectedTrainId, "Cleared when the train is gone.");

        selection.Select(SecondTrainId);
        state.Schedule = CreatePlan();
        Assert.IsNull(selection.SelectedTrainId, "Cleared when the plan is replaced.");
    }

    [TestMethod]
    public async Task TwoTrainsWithTheSameNumberEachDrawOnlyTheirOwnLabels()
    {
        var plan = CreatePlan(secondNumber: 101);
        await using var context = NewContext(plan);
        var graph = RenderGraph(context, selectedTrainId: null);

        foreach (var drawing in graph.Instance.Schedule!.TrainDrawings)
        {
            var id = drawing.Train.Id;
            Assert.IsTrue(drawing.MinuteLabels.All(m => ReferenceEquals(m.Train, drawing.Train)), $"Minute labels of train {id}");
            Assert.HasCount(drawing.MinuteLabels.Count, graph.FindAll($"g.train-minutes[data-train-id='{id}'] text"), $"Minute labels of train {id}");
            Assert.HasCount(1, graph.FindAll($"g.train-labels[data-train-id='{id}'] textPath"), $"Identity labels of train {id}");
        }
    }

    [TestMethod]
    public async Task ATrainExpandedOnlyBecauseItWasSelectedIsCollapsedWhenAnotherIsSelected()
    {
        await using var context = NewContext(CreatePlan());
        var selection = context.Services.GetRequiredService<ITrainSelectionService>();
        var editor = context.Render<TrainsEditor>();

        selection.Select(FirstTrainId);
        selection.Select(SecondTrainId);

        editor.WaitForAssertion(() =>
        {
            Assert.IsFalse(Row(editor, FirstTrainId).ClassList.Contains("expanded"));
            Assert.IsTrue(Row(editor, SecondTrainId).ClassList.Contains("expanded"));
        });
    }

    [TestMethod]
    public async Task ATrainTheUserExpandedStaysExpandedWhenAnotherIsSelected()
    {
        await using var context = NewContext(CreatePlan());
        var selection = context.Services.GetRequiredService<ITrainSelectionService>();
        selection.Select(SecondTrainId);
        var editor = context.Render<TrainsEditor>();

        await editor.InvokeAsync(() => Row(editor, FirstTrainId).QuerySelector("button.toggle")!.Click());
        selection.Select(SecondTrainId);

        editor.WaitForAssertion(() =>
        {
            Assert.IsTrue(Row(editor, FirstTrainId).ClassList.Contains("expanded"));
            Assert.IsTrue(Row(editor, SecondTrainId).ClassList.Contains("expanded"));
        });
    }

    [TestMethod]
    public async Task TheExpanderOfTheSelectedTrainStillCollapsesIt()
    {
        await using var context = NewContext(CreatePlan());
        context.Services.GetRequiredService<ITrainSelectionService>().Select(SecondTrainId);
        var editor = context.Render<TrainsEditor>();

        await Row(editor, SecondTrainId).QuerySelector("button.toggle")!.ClickAsync(new MouseEventArgs());

        Assert.IsFalse(Row(editor, SecondTrainId).ClassList.Contains("expanded"));
        Assert.IsTrue(Row(editor, SecondTrainId).ClassList.Contains("selected"));
    }

    private static AngleSharp.Dom.IElement Row(IRenderedComponent<TrainsEditor> editor, int trainId) =>
        editor.Find($"tr.train[data-train-id='{trainId}']");

    private static IRenderedComponent<GraphicalScheduleEditor> RenderGraph(BunitContext context, int? selectedTrainId) =>
        context.Render<GraphicalScheduleEditor>(parameters => parameters
            .Add(p => p.Schedule, CreateGraph())
            .Add(p => p.SelectedTrainId, selectedTrainId)
            .Add(p => p.OnTrainClicked, (int? _) => { }));

    private static GraphSchedule CreateGraph()
    {
        var timetable = CreatePlan().Timetable;
        return new GraphSchedule(timetable.TimetableStretches.Single(), timetable);
    }

    private static Plan CreatePlan(int secondNumber = 102)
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
        var category = new TrainCategory { Id = 1, Prefix = "G", Name = "G" };
        timetable.TrainCategories.Add(category);
        AddTrain(timetable, category, FirstTrainId, 101, alpha, beta, Time.FromHourAndMinute(8, 0));
        AddTrain(timetable, category, SecondTrainId, secondNumber, alpha, beta, Time.FromHourAndMinute(9, 0));
        return Plan.Create("Test", timetable);
    }

    private static void AddTrain(Timetable timetable, TrainCategory category, int id, int number, Station from, Station to, Time departure)
    {
        var train = new Train(id, category, number) { Category = category };
        _ = train.Add(new StationCall(id * 10 + 1, from["1"], departure, departure));
        _ = train.Add(new StationCall(id * 10 + 2, to["1"], departure.AddMinutes(30), departure.AddMinutes(30)));
        timetable.Add(train);
    }

    // The services the graph and the Trains editor inject, with a translator that answers with the resource key.
    private static BunitContext NewContext(Plan plan)
    {
        var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddLogging();
        context.Services.AddSingleton<Translator>(key => key ?? string.Empty);
        context.Services.AddSingleton<BrowserStorageService>();
        context.Services.AddSingleton<CrossWindowSyncService>();
        // A clock that stands still, so no debounced save or validation runs behind the test's back.
        context.Services.AddSingleton<TimeProvider>(new TestTimeProvider());
        context.Services.AddSingleton<ScheduleStateService>();
        context.Services.AddSingleton<ValidationStateService>();
        context.Services.AddSingleton<ITrainSelectionService, TrainSelectionService>();
        context.Services.GetRequiredService<ScheduleStateService>().Schedule = plan;
        return context;
    }
}
