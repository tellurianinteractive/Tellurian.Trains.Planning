using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Tellurian.Trains.Planning.Components.Pages;
using Tellurian.Trains.Planning.Components.Scheduling;
using Tellurian.Trains.Planning.Components.Services;

namespace Tellurian.Trains.Planning.Components.Tests;

/// <summary>
/// The menu of a train in the graphical timetable: asked for by a right-click or from the keyboard, and what its items
/// do. See <see cref="GraphInteractionFixture"/> for the plan.
/// </summary>
[TestClass]
public sealed class TrainContextMenuTests
{
    private const int FirstTrainId = GraphInteractionFixture.FirstTrainId;
    private const int SecondTrainId = GraphInteractionFixture.SecondTrainId;

    [TestMethod]
    public async Task ARightClickOnATrainAsksForItsMenuWhereThePointerIs()
    {
        await using var context = GraphInteractionFixture.NewContext(GraphInteractionFixture.CreatePlan());
        List<TrainMenuRequest> requests = [];
        var graph = RenderGraph(context, requests);

        await graph.Find($"g.train-lines[data-train-id='{SecondTrainId}']").ContextMenuAsync(new MouseEventArgs { ClientX = 120, ClientY = 80 });

        Assert.AreEqual(new TrainMenuRequest(SecondTrainId, 120, 80), requests.Single());
    }

    [TestMethod]
    public async Task ShiftF10OrTheMenuKeyAsksForTheSelectedTrainsMenuWithoutAPlace()
    {
        await using var context = GraphInteractionFixture.NewContext(GraphInteractionFixture.CreatePlan());
        List<TrainMenuRequest> requests = [];
        var graph = RenderGraph(context, requests);

        await graph.Find(".graph-container").KeyDownAsync(new KeyboardEventArgs { Key = "F10", ShiftKey = true });
        await graph.Find(".graph-container").KeyDownAsync(new KeyboardEventArgs { Key = "ContextMenu" });
        await graph.Find(".graph-container").KeyDownAsync(new KeyboardEventArgs { Key = "F10" });

        Assert.HasCount(2, requests);
        Assert.IsTrue(requests.All(r => r == new TrainMenuRequest(FirstTrainId)));
    }

    [TestMethod]
    public async Task TheMenuSelectsTheTrainAndOffersItsItems()
    {
        var plan = GraphInteractionFixture.CreatePlan();
        await using var context = GraphInteractionFixture.NewContext(plan);
        var tab = context.Render<GraphicalTimetableTab>();

        await OpenMenuAsync(tab, SecondTrainId);

        Assert.AreEqual($"{SecondTrainId}", tab.Find("g.train-lines.selected").GetAttribute("data-train-id"));
        var menu = tab.Find(".train-menu[role='menu']");
        Assert.IsNotNull(menu.QuerySelector("button.edit[role='menuitem']"));
        Assert.IsNotNull(menu.QuerySelector("button.duplicate[role='menuitem']"));
        Assert.IsFalse(menu.QuerySelector("button.delete")!.HasAttribute("disabled"), "Nothing uses the train.");
        Assert.AreEqual("true", menu.QuerySelector("button.category[data-category-id='1']")!.GetAttribute("aria-checked"));
    }

    [TestMethod]
    public async Task EscOrAClickOutsideClosesTheMenu()
    {
        await using var context = GraphInteractionFixture.NewContext(GraphInteractionFixture.CreatePlan());
        var tab = context.Render<GraphicalTimetableTab>();

        await OpenMenuAsync(tab, FirstTrainId);
        await tab.Find(".train-menu").KeyDownAsync(new KeyboardEventArgs { Key = "Escape" });
        Assert.IsEmpty(tab.FindAll(".train-menu"));

        await OpenMenuAsync(tab, FirstTrainId);
        await tab.Find(".train-menu-backdrop").ClickAsync(new MouseEventArgs());
        Assert.IsEmpty(tab.FindAll(".train-menu"));
    }

    [TestMethod]
    public async Task ChoosingACategoryGivesItToTheTrain()
    {
        var plan = GraphInteractionFixture.CreatePlan();
        var freight = new TrainCategory { Id = 2, Prefix = "F", Name = "Freight" };
        plan.Timetable.TrainCategories.Add(freight);
        await using var context = GraphInteractionFixture.NewContext(plan);
        var tab = context.Render<GraphicalTimetableTab>();

        await OpenMenuAsync(tab, SecondTrainId);
        await tab.Find(".train-menu button.category[data-category-id='2']").ClickAsync(new MouseEventArgs());

        var train = plan.Timetable.Trains.Single(t => t.Id == SecondTrainId);
        Assert.AreEqual(freight, train.Category);
        Assert.AreEqual(2, train.CategoryId);
        Assert.IsEmpty(tab.FindAll(".train-menu"));
    }

    [TestMethod]
    public async Task DeletingAsksFirstThenRemovesTheTrain()
    {
        var plan = GraphInteractionFixture.CreatePlan();
        await using var context = GraphInteractionFixture.NewContext(plan);
        var tab = context.Render<GraphicalTimetableTab>();

        await OpenMenuAsync(tab, SecondTrainId);
        await tab.Find(".train-menu button.delete").ClickAsync(new MouseEventArgs());
        Assert.HasCount(2, plan.Timetable.Trains, "Nothing is deleted before it is confirmed.");
        await tab.Find(".confirm-dialog button.danger").ClickAsync(new MouseEventArgs());

        Assert.DoesNotContain(t => t.Id == SecondTrainId, plan.Timetable.Trains);
        Assert.IsEmpty(tab.FindAll(".confirm-dialog"));
    }

    [TestMethod]
    public async Task DuplicatingOpensTheCloneDialogWithTheTrainChosen()
    {
        await using var context = GraphInteractionFixture.NewContext(GraphInteractionFixture.CreatePlan());
        var tab = context.Render<GraphicalTimetableTab>();

        await OpenMenuAsync(tab, SecondTrainId);
        await tab.Find(".train-menu button.duplicate").ClickAsync(new MouseEventArgs());

        var chosen = tab.FindAll(".shift-trains-dialog option").Where(o => o.HasAttribute("selected")).Select(o => o.GetAttribute("value")).ToList();
        Assert.AreSequenceEqual([$"{SecondTrainId}"], chosen);
        Assert.IsEmpty(tab.FindAll(".train-menu"));
    }

    [TestMethod]
    public async Task EditOpensTheTrainInTheTrainsTab()
    {
        await using var context = GraphInteractionFixture.NewContext(GraphInteractionFixture.CreatePlan());
        var tab = context.Render<GraphicalTimetableTab>();

        await OpenMenuAsync(tab, SecondTrainId);
        await tab.Find(".train-menu button.edit").ClickAsync(new MouseEventArgs());

        Assert.EndsWith("/trains", context.Services.GetRequiredService<NavigationManager>().Uri);
    }

    [TestMethod]
    public async Task DeleteIsDisabledWithTheReasonWhenADutyRunsTheTrain()
    {
        var plan = GraphInteractionFixture.CreatePlan();
        var train = plan.Timetable.Trains.Single(t => t.Id == SecondTrainId);
        var duty = plan.CreateDriverDuty();
        _ = duty.Add(new ScheduledTrainPart(train.Calls.First(), train.Calls.Last()));
        await using var context = GraphInteractionFixture.NewContext(plan);
        var tab = context.Render<GraphicalTimetableTab>();

        await OpenMenuAsync(tab, SecondTrainId);

        var delete = tab.Find(".train-menu button.delete");
        Assert.IsTrue(delete.HasAttribute("disabled"));
        Assert.IsFalse(string.IsNullOrEmpty(delete.ParentElement!.GetAttribute("title")), "The wrapper says why.");
    }

    [TestMethod]
    public async Task DeletingTheSelectedTrainLeavesNoTrainSelected()
    {
        var plan = GraphInteractionFixture.CreatePlan();
        await using var context = GraphInteractionFixture.NewContext(plan);
        var tab = context.Render<GraphicalTimetableTab>();

        await OpenMenuAsync(tab, SecondTrainId);
        await tab.Find(".train-menu button.delete").ClickAsync(new MouseEventArgs());
        await tab.Find(".confirm-dialog button.danger").ClickAsync(new MouseEventArgs());

        Assert.IsNull(context.Services.GetRequiredService<ITrainSelectionService>().SelectedTrainId);
        Assert.IsEmpty(tab.FindAll(".time-handles, .train-move"));
    }

    [TestMethod]
    public async Task FromTheKeyboardTheMenuIsPlacedAtTheTrainsLine()
    {
        await using var context = GraphInteractionFixture.NewContext(GraphInteractionFixture.CreatePlan());
        var tab = context.Render<GraphicalTimetableTab>();

        await tab.Find(".graph-container").KeyDownAsync(new KeyboardEventArgs { Key = "F10", ShiftKey = true });

        Assert.HasCount(1, tab.FindAll(".train-menu"));
        var show = context.JSInterop.Invocations.Single(i => i.Identifier == "show");
        Assert.IsNull(show.Arguments[1], "No pointer position: the script places the menu at the train's line.");
        Assert.IsNull(show.Arguments[2]);
        Assert.AreEqual($"path.hit[data-train-id=\"{FirstTrainId}\"]", show.Arguments[4]);
    }

    [TestMethod]
    public async Task ARightClickOnATimeHandleAsksForTheTrainsMenu()
    {
        await using var context = GraphInteractionFixture.NewContext(GraphInteractionFixture.CreatePlan());
        List<TrainMenuRequest> requests = [];
        var graph = context.Render<GraphicalScheduleEditor>(parameters => parameters
            .Add(p => p.Schedule, GraphInteractionFixture.CreateGraph(context))
            .Add(p => p.SelectedTrainId, FirstTrainId)
            .Add(p => p.OnTrainClicked, (int? _) => { })
            .Add(p => p.OnCallTimeShifted, (CallTimeShift _) => { })
            .Add(p => p.OnTrainMenuRequested, (TrainMenuRequest request) => requests.Add(request)));

        await graph.Find("rect.handle").ContextMenuAsync(new MouseEventArgs { ClientX = 30, ClientY = 40 });

        Assert.AreEqual(new TrainMenuRequest(FirstTrainId, 30, 40), requests.Single());
    }

    [TestMethod]
    public async Task ARightClickOnAnEmptyPartOfTheGraphAsksForTheSelectedTrainsMenu()
    {
        await using var context = GraphInteractionFixture.NewContext(GraphInteractionFixture.CreatePlan());
        List<TrainMenuRequest> requests = [];
        var graph = RenderGraph(context, requests);

        await graph.Find(".graph-container").ContextMenuAsync(new MouseEventArgs { ClientX = 200, ClientY = 10 });

        Assert.AreEqual(new TrainMenuRequest(FirstTrainId, 200, 10), requests.Single());
    }

    [TestMethod]
    public async Task TheBrowsersOwnEventAfterShiftF10DoesNotAskForTheMenuAgain()
    {
        await using var context = GraphInteractionFixture.NewContext(GraphInteractionFixture.CreatePlan());
        List<TrainMenuRequest> requests = [];
        var graph = RenderGraph(context, requests);

        await graph.Find(".graph-container").KeyDownAsync(new KeyboardEventArgs { Key = "F10", ShiftKey = true });
        await graph.Find(".graph-container").ContextMenuAsync(new MouseEventArgs { ClientX = 5, ClientY = 5 });

        Assert.AreEqual(new TrainMenuRequest(FirstTrainId), requests.Single());
    }

    [TestMethod]
    public async Task ARightClickWellAfterShiftF10AsksForTheMenuAtThePointer()
    {
        await using var context = GraphInteractionFixture.NewContext(GraphInteractionFixture.CreatePlan());
        List<TrainMenuRequest> requests = [];
        var graph = RenderGraph(context, requests);

        await graph.Find(".graph-container").KeyDownAsync(new KeyboardEventArgs { Key = "F10", ShiftKey = true });
        ((TestTimeProvider)context.Services.GetRequiredService<TimeProvider>()).Advance(TimeSpan.FromSeconds(1));
        await graph.Find(".graph-container").ContextMenuAsync(new MouseEventArgs { ClientX = 5, ClientY = 5 });

        Assert.AreSequenceEqual([new TrainMenuRequest(FirstTrainId), new TrainMenuRequest(FirstTrainId, 5, 5)], requests);
    }

    private static Task OpenMenuAsync(IRenderedComponent<GraphicalTimetableTab> tab, int trainId) =>
        tab.Find($"g.train-lines[data-train-id='{trainId}']").ContextMenuAsync(new MouseEventArgs { ClientX = 50, ClientY = 50 });

    private static IRenderedComponent<GraphicalScheduleEditor> RenderGraph(BunitContext context, List<TrainMenuRequest> requests) =>
        context.Render<GraphicalScheduleEditor>(parameters => parameters
            .Add(p => p.Schedule, GraphInteractionFixture.CreateGraph(context))
            .Add(p => p.SelectedTrainId, FirstTrainId)
            .Add(p => p.OnTrainClicked, (int? _) => { })
            .Add(p => p.OnTrainMenuRequested, (TrainMenuRequest request) => requests.Add(request)));
}
