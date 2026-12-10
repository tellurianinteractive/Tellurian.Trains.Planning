using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Tellurian.Trains.Planning.App.Translations;
using Tellurian.Trains.Planning.Components.Locations;
using Tellurian.Trains.Planning.Components.Pages;
using Tellurian.Trains.Planning.Components.Services;

namespace Tellurian.Trains.Planning.Components.Tests;

/// <summary>
/// Editing train controllers on the Operation locations tab: the catalogue below the locations, and the choice of
/// train controller on a location's form. A branch: Juliet (manned) — Bravo (unmanned) — a block post — Echo
/// (unmanned).
/// </summary>
[TestClass]
public sealed class TrainControllerEditingTests
{
    private const int JulietId = 1;
    private const int BravoId = 2;
    private const int BlockPostId = 3;

    [TestMethod]
    public async Task AddingATrainControllerPutsItInTheCatalogue()
    {
        var plan = CreateBranch();
        await using var context = NewContext(plan);
        var editor = context.Render<TrainControllersEditor>(parameters => parameters.Add(p => p.Plan, plan));

        await ButtonWithText(editor, "AddTrainController").ClickAsync(new MouseEventArgs());

        Assert.AreEqual("TrainController 1", plan.Timetable.TrainControllers.Single().Name);
        Assert.HasCount(1, editor.FindAll("tbody tr"));
    }

    [TestMethod]
    public async Task ANewTrainControllerIsNotGivenTheNameOfOneStillInUse()
    {
        var plan = CreateBranch();
        await using var context = NewContext(plan);
        var editor = context.Render<TrainControllersEditor>(parameters => parameters.Add(p => p.Plan, plan));
        await ButtonWithText(editor, "AddTrainController").ClickAsync(new MouseEventArgs());
        await ButtonWithText(editor, "AddTrainController").ClickAsync(new MouseEventArgs());

        plan.Timetable.TrainControllers.Remove(plan.Timetable.TrainControllers.First());
        await ButtonWithText(editor, "AddTrainController").ClickAsync(new MouseEventArgs());

        Assert.AreSequenceEqual(["TrainController 2", "TrainController 3"], plan.Timetable.TrainControllers.Select(c => c.Name).ToArray());
    }

    [TestMethod]
    public async Task NamePhoneAndSeatAreEditedInTheRow()
    {
        var plan = CreateBranch();
        var controller = plan.Timetable.CreateTrainController("New");
        await using var context = NewContext(plan);
        var editor = context.Render<TrainControllersEditor>(parameters => parameters.Add(p => p.Plan, plan));

        await editor.Find("input.name").ChangeAsync(new ChangeEventArgs { Value = "Zugleiter Nebenbahn" });
        await editor.Find("input.num").ChangeAsync(new ChangeEventArgs { Value = "12" });
        var seat = editor.Find("tbody select");
        // Only a manned station is offered as a seat, after the desk of its own.
        Assert.AreSequenceEqual(["", $"{JulietId}"], seat.QuerySelectorAll("option").Select(o => o.GetAttribute("value")).ToArray());
        await seat.ChangeAsync(new ChangeEventArgs { Value = $"{JulietId}" });

        Assert.AreEqual("Zugleiter Nebenbahn", controller.Name);
        Assert.AreEqual(12, controller.PhoneNumber);
        Assert.AreSame(Location(plan, JulietId), plan.Timetable.StationOf(controller));
    }

    [TestMethod]
    public async Task ATrainControllerWorkingALocationCannotBeDeletedUntilItIsReleased()
    {
        var plan = CreateBranch();
        var controller = plan.Timetable.CreateTrainController("Zugleiter");
        Assert.IsTrue(plan.Timetable.SetTrainController(Location(plan, BravoId), controller));
        await using var context = NewContext(plan);
        var editor = context.Render<TrainControllersEditor>(parameters => parameters.Add(p => p.Plan, plan));

        var delete = ButtonWithText(editor, "Delete");
        Assert.IsTrue(delete.HasAttribute("disabled"));
        Assert.Contains("TrainControllerReferenced", delete.GetAttribute("title") ?? "", StringComparison.Ordinal);
        Assert.Contains("Bravo", delete.GetAttribute("title") ?? "", StringComparison.Ordinal);
        Assert.Contains("Bravo", editor.Find("td.locations").TextContent, StringComparison.Ordinal);

        plan.Timetable.SetTrainController(Location(plan, BravoId), null);
        editor.Render();
        await ButtonWithText(editor, "Delete").ClickAsync(new MouseEventArgs());

        Assert.IsEmpty(plan.Timetable.TrainControllers);
    }

    [TestMethod]
    public async Task ChoosingATrainControllerOnTheLocationFormMakesItWorkTheLocationAndEndsTheDispatchStretchThere()
    {
        var plan = CreateBranch();
        var controller = plan.Timetable.CreateTrainController("Zugleiter");
        await using var context = NewContext(plan);
        var tab = context.Render<OperationLocationsTab>();

        await EditLocationAsync(tab, "Bravo");
        var choice = WorkedByTrainControllerField(tab).QuerySelector("select");
        Assert.IsNotNull(choice);
        Assert.IsFalse(choice.HasAttribute("disabled"));
        await choice.ChangeAsync(new ChangeEventArgs { Value = $"{controller.Id}" });

        var bravo = Location(plan, BravoId);
        Assert.AreEqual(controller, plan.Timetable.TrainControllerOf(bravo));
        // The dispatch stretches are generated again, ending where the train controller works.
        Assert.Contains(stretch => stretch.From.Id == JulietId && stretch.To.Equals(bravo), plan.Timetable.DispatchStretches);
        Assert.Contains("TrainControllerOverridesControlledBy", tab.Markup, StringComparison.Ordinal);
    }

    [TestMethod]
    public async Task ABlockPostShowsTheChoiceWithoutLettingItBeMade()
    {
        var plan = CreateBranch();
        plan.Timetable.CreateTrainController("Zugleiter");
        await using var context = NewContext(plan);
        var tab = context.Render<OperationLocationsTab>();

        await EditLocationAsync(tab, "Block post");

        var choice = WorkedByTrainControllerField(tab).QuerySelector("select");
        Assert.IsNotNull(choice);
        Assert.IsTrue(choice.HasAttribute("disabled"));
        Assert.Contains("TrainControllerNotPossibleHint", tab.Markup, StringComparison.Ordinal);
    }

    private static Plan CreateBranch()
    {
        var layout = new Layout { Name = "Branch" };
        var juliet = layout.Add(new Station(JulietId, "Juliet", "J") { IsManned = true });
        var bravo = layout.Add(new Station(BravoId, "Bravo", "B"));
        var block = layout.Add(new SignalControlledLocation(BlockPostId, "Block post", "Bp"));
        var echo = layout.Add(new Station(4, "Echo", "E"));
        OperationLocation[] all = [juliet, bravo, block, echo];
        foreach (var location in all) location.Add(new StationTrack(location.Id * 10, "1") { DisplayOrder = 1 });
        for (var i = 0; i < all.Length - 1; i++) layout.Add(new TrackStretch(i + 1, all[i], all[i + 1], 10));
        return Plan.Create("Branch", new Timetable("Branch", layout));
    }

    // The services the editors inject, with a translator that answers with the resource key so the markup names
    // the texts it shows.
    private static BunitContext NewContext(Plan plan)
    {
        var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddSingleton<Translator>(key => key ?? string.Empty);
        context.Services.AddSingleton<BrowserStorageService>();
        context.Services.AddSingleton<CrossWindowSyncService>();
        // A clock that stands still, so no debounced save or validation runs behind the test's back.
        context.Services.AddSingleton<TimeProvider>(new TestTimeProvider());
        context.Services.AddSingleton<ScheduleStateService>();
        context.Services.GetRequiredService<ScheduleStateService>().Schedule = plan;
        return context;
    }

    private static OperationLocation Location(Plan plan, int id) =>
        plan.Layout.OperationLocations.Single(location => location.Id == id);

    private static AngleSharp.Dom.IElement ButtonWithText<TComponent>(IRenderedComponent<TComponent> component, string text)
        where TComponent : Microsoft.AspNetCore.Components.IComponent =>
        component.FindAll("button").Single(button => button.TextContent.Contains(text, StringComparison.Ordinal));

    private static Task EditLocationAsync(IRenderedComponent<OperationLocationsTab> tab, string name) =>
        tab.FindAll("tr").First(row => row.TextContent.Contains(name, StringComparison.Ordinal))
            .QuerySelectorAll("button").Single(button => button.TextContent.Contains("Edit", StringComparison.Ordinal))
            .ClickAsync(new MouseEventArgs());

    private static AngleSharp.Dom.IElement WorkedByTrainControllerField(IRenderedComponent<OperationLocationsTab> tab) =>
        tab.FindAll(".field").Single(field => field.TextContent.Contains("WorkedByTrainController", StringComparison.Ordinal));
}
