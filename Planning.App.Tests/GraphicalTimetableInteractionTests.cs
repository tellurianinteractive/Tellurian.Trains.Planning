using System.Text.Json;
using Microsoft.Playwright;
using Tellurian.Trains.Models.Timetables;
using static Microsoft.Playwright.Assertions;

namespace Tellurian.Trains.Planning.App.Tests;

/// <summary>
/// End-to-end cover for selecting a train in the graphical timetable: click to select, Esc to clear, double-click to
/// open it in the Trains tab (or in a Trains pane beside the graph in the Workspace), and the list of conflicts
/// selecting the train a conflict is about; dragging a time handle of the selected train, Esc to cancel the drag and
/// Ctrl+Z to undo it; dragging the selected train's line to move the whole train; and the menu of a train. Train 101 runs Alpha → Beta while 102 runs Beta → Alpha on the same single
/// track, so the two meet on the line and the plan has a conflict about them.
/// </summary>
[TestClass]
public sealed class GraphicalTimetableInteractionTests : PlaywrightTestBase
{
    private const string ScheduleStorageKey = "planning.schedule.v2";
    private const string DockLayoutStorageKey = "planning.dock.layout.v1";
    private const int FirstTrainId = 1;
    private const int SecondTrainId = 2;

    private static PageGotoOptions Idle => new() { WaitUntil = WaitUntilState.NetworkIdle };

    [TestMethod]
    public async Task Clicking_a_train_selects_it_and_Esc_clears_the_selection()
    {
        await OpenTheGraphAsync();

        await TrainLabel(FirstTrainId).ClickAsync();

        await Expect(Page.Locator($"g.train-lines.selected[data-train-id='{FirstTrainId}']")).ToHaveCountAsync(1);
        await Expect(Page.Locator("svg.has-selection")).ToHaveCountAsync(1);

        await Page.Keyboard.PressAsync("Escape");

        await Expect(Page.Locator("g.train-lines.selected")).ToHaveCountAsync(0);
        await Expect(Page.Locator("svg.has-selection")).ToHaveCountAsync(0);
    }

    [TestMethod]
    public async Task Clicking_the_empty_graph_clears_the_selection()
    {
        await OpenTheGraphAsync();
        await TrainLabel(SecondTrainId).ClickAsync();
        await Expect(Page.Locator($"g.train-lines.selected[data-train-id='{SecondTrainId}']")).ToHaveCountAsync(1);

        await Page.Locator(".graph-container svg").First.ClickAsync(new LocatorClickOptions { Position = new Position { X = 5, Y = 5 } });

        await Expect(Page.Locator("g.train-lines.selected")).ToHaveCountAsync(0);
    }

    [TestMethod]
    public async Task Double_clicking_a_train_opens_it_expanded_in_the_Trains_tab()
    {
        await OpenTheGraphAsync();

        await TrainLabel(SecondTrainId).DblClickAsync();

        await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("/trains$"));
        var row = Page.Locator($"tr.train[data-train-id='{SecondTrainId}']");
        await Expect(row).ToHaveClassAsync(new System.Text.RegularExpressions.Regex(@"\bexpanded\b"));
        await Expect(row).ToHaveClassAsync(new System.Text.RegularExpressions.Regex(@"\bselected\b"));
        await Expect(Page.Locator("tr.detail")).ToHaveCountAsync(1);
    }

    [TestMethod]
    public async Task Double_clicking_a_train_beside_a_docked_Trains_pane_shows_it_there_without_leaving_the_Workspace()
    {
        var layout = JsonSerializer.Serialize(
            "{\"$type\":\"Split\",\"Orientation\":0,\"Ratio\":0.5," +
            "\"First\":{\"$type\":\"Leaf\",\"ViewId\":\"graphical-timetable\"}," +
            "\"Second\":{\"$type\":\"Leaf\",\"ViewId\":\"trains\"}}");
        await Context.AddInitScriptAsync($"window.localStorage.setItem('{DockLayoutStorageKey}', {layout});");
        await SeedPlanAsync();
        await Page.GotoAppAsync("/workspace", Idle);
        await Expect(TrainLabel(FirstTrainId)).ToBeVisibleAsync();

        await TrainLabel(FirstTrainId).DblClickAsync();

        await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("/workspace$"));
        var row = Page.Locator($"tr.train[data-train-id='{FirstTrainId}']");
        await Expect(row).ToHaveClassAsync(new System.Text.RegularExpressions.Regex(@"\bexpanded\b"));
        await Expect(Page.Locator($"g.train-lines.selected[data-train-id='{FirstTrainId}']")).ToHaveCountAsync(1);
    }

    [TestMethod]
    public async Task Choosing_a_train_conflict_in_the_list_selects_the_train_in_the_graph()
    {
        await OpenTheGraphAsync();
        await Expect(Page.Locator(".indicator-btn .badge")).ToBeVisibleAsync();

        await Page.Locator(".indicator-btn").ClickAsync();
        // The two trains meeting on the single track line is answered in the graph.
        await Page.Locator(".panel li.conflict", new PageLocatorOptions { HasTextString = "overlaps in time" }).ClickAsync();

        await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("/graphical-timetable$"));
        await Expect(Page.Locator("g.train-lines.selected")).ToHaveCountAsync(1);
    }

    [TestMethod]
    public async Task Dragging_a_departure_handle_moves_it_and_every_later_time_and_Ctrl_Z_undoes_it()
    {
        await OpenTheGraphAsync();
        await TrainLabel(FirstTrainId).ClickAsync();
        // Train 101 leaves Alpha 08:00 and arrives at Beta 08:30; the departure is dragged seven minutes later.
        await Expect(HandleTitle(ArrivalAtBeta)).ToHaveTextAsync(EndsWith("08:30"));

        await DragAsync(Handle(DepartureFromAlpha), minutes: 7, release: true);

        await Expect(HandleTitle(ArrivalAtBeta)).ToHaveTextAsync(EndsWith("08:37"));
        await Expect(HandleTitle(DepartureFromAlpha)).ToHaveTextAsync(EndsWith("08:07"));
        await Expect(Page.Locator($"g.train-lines.selected[data-train-id='{FirstTrainId}']")).ToHaveCountAsync(1);
        await WaitForStoredTextAsync("08:37");
        await Expect(UndoButton).ToBeEnabledAsync();

        await Page.Keyboard.PressAsync("Control+z");

        await Expect(HandleTitle(ArrivalAtBeta)).ToHaveTextAsync(EndsWith("08:30"));
        await Expect(UndoButton).ToBeDisabledAsync();
    }

    [TestMethod]
    public async Task Esc_while_dragging_a_handle_cancels_the_drag()
    {
        await OpenTheGraphAsync();
        await TrainLabel(FirstTrainId).ClickAsync();

        await DragAsync(Handle(DepartureFromAlpha), minutes: 7, release: false);
        await Expect(Page.Locator("g.time-handles g.ghost")).ToHaveCountAsync(1);
        await Expect(Page.Locator("g.time-handles text.drag-time")).ToHaveTextAsync("08:07");
        await Page.Keyboard.PressAsync("Escape");
        await Page.Mouse.UpAsync();

        await Expect(Page.Locator("g.time-handles g.ghost")).ToHaveCountAsync(0);
        await Expect(HandleTitle(ArrivalAtBeta)).ToHaveTextAsync(EndsWith("08:30"));
        await Expect(Page.Locator($"g.train-lines.selected[data-train-id='{FirstTrainId}']")).ToHaveCountAsync(1);
        await Expect(UndoButton).ToBeDisabledAsync();
    }

    [TestMethod]
    public async Task Dragging_the_selected_trains_line_moves_the_whole_train_and_Ctrl_Z_undoes_it()
    {
        await OpenTheGraphAsync();
        await TrainLabel(FirstTrainId).ClickAsync();
        var (x, y) = await MiddleOfTheRunAsync();

        // A plain click on the line keeps the train selected and moves nothing.
        await Page.Mouse.ClickAsync(x, y);
        await Expect(Page.Locator($"g.train-lines.selected[data-train-id='{FirstTrainId}']")).ToHaveCountAsync(1);
        await Expect(UndoButton).ToBeDisabledAsync();

        await DragAtAsync(x, y, minutes: 7, release: false);
        await Expect(Page.Locator("g.train-move g.ghost")).ToHaveCountAsync(1);
        await Expect(Page.Locator("g.train-move text.drag-time")).ToHaveTextAsync("08:07");
        await Page.Mouse.UpAsync();

        await Expect(HandleTitle(DepartureFromAlpha)).ToHaveTextAsync(EndsWith("08:07"));
        await Expect(HandleTitle(ArrivalAtBeta)).ToHaveTextAsync(EndsWith("08:37"));
        await Expect(Page.Locator($"g.train-lines.selected[data-train-id='{FirstTrainId}']")).ToHaveCountAsync(1);
        await WaitForStoredTextAsync("08:37");

        await Page.Keyboard.PressAsync("Control+z");

        await Expect(HandleTitle(DepartureFromAlpha)).ToHaveTextAsync(EndsWith("08:00"));
        await Expect(HandleTitle(ArrivalAtBeta)).ToHaveTextAsync(EndsWith("08:30"));
    }

    [TestMethod]
    public async Task Right_clicking_a_train_opens_its_menu_where_a_category_can_be_chosen()
    {
        await OpenTheGraphAsync();

        await TrainLabel(SecondTrainId).ClickAsync(new LocatorClickOptions { Button = MouseButton.Right });

        await Expect(Page.Locator($"g.train-lines.selected[data-train-id='{SecondTrainId}']")).ToHaveCountAsync(1);
        await Expect(Menu).ToBeVisibleAsync();
        await Expect(Menu.Locator("button.edit")).ToBeFocusedAsync();
        await Page.Keyboard.PressAsync("ArrowDown");
        await Expect(Menu.Locator("button.duplicate")).ToBeFocusedAsync();
        await Page.ScreenshotAsync(new PageScreenshotOptions { Path = ScreenshotPath("graph-train-menu.png") });

        var other = Menu.Locator("button.category:not(.current)").First;
        var categoryId = await other.GetAttributeAsync("data-category-id");
        await other.ClickAsync();
        await Expect(Menu).ToHaveCountAsync(0);

        await TrainLabel(SecondTrainId).ClickAsync(new LocatorClickOptions { Button = MouseButton.Right });
        await Expect(Menu.Locator($"button.category[data-category-id='{categoryId}']")).ToHaveAttributeAsync("aria-checked", "true");
        // Esc reaches the menu only once it has taken the focus, which it does just after it is drawn.
        await Expect(Menu.Locator("button.edit")).ToBeFocusedAsync();
        await Page.Keyboard.PressAsync("Escape");
        await Expect(Menu).ToHaveCountAsync(0);
    }

    [TestMethod]
    public async Task Deleting_a_train_from_its_menu_removes_it_once_confirmed()
    {
        await OpenTheGraphAsync();

        await TrainLabel(SecondTrainId).ClickAsync(new LocatorClickOptions { Button = MouseButton.Right });
        await Menu.Locator("button.delete").ClickAsync();
        await Expect(Page.Locator("g.train-lines")).ToHaveCountAsync(2);
        await Page.Locator(".confirm-dialog button.danger").ClickAsync();

        await Expect(Page.Locator("g.train-lines")).ToHaveCountAsync(1);
        await Expect(Page.Locator($"g.train-lines[data-train-id='{SecondTrainId}']")).ToHaveCountAsync(0);
    }

    [TestMethod]
    public async Task The_menu_opens_from_the_keyboard_and_gives_the_focus_back_to_the_graph_when_it_closes()
    {
        await OpenTheGraphAsync();
        await TrainLabel(FirstTrainId).ClickAsync();

        await Page.Keyboard.PressAsync("Shift+F10");
        await Expect(Menu).ToBeVisibleAsync();
        await Expect(Menu.Locator("button.edit")).ToBeFocusedAsync();

        await Page.Keyboard.PressAsync("Escape");
        await Expect(Menu).ToHaveCountAsync(0);
        await Expect(Page.Locator(".graph-container")).ToBeFocusedAsync();

        // The graph's own keys work at once: Esc now clears the selection.
        await Page.Keyboard.PressAsync("Escape");
        await Expect(Page.Locator("g.train-lines.selected")).ToHaveCountAsync(0);

        // A chosen item gives the focus back too.
        await TrainLabel(SecondTrainId).ClickAsync(new LocatorClickOptions { Button = MouseButton.Right });
        await Menu.Locator("button.category:not(.current)").First.ClickAsync();
        await Expect(Page.Locator(".graph-container")).ToBeFocusedAsync();
    }

    private ILocator Menu => Page.Locator(".train-menu[role='menu']");

    // A point on train 101's line halfway between its departure from Alpha and its arrival at Beta, clear of its
    // handles and of train 102, which it meets two thirds of the way.
    private async Task<(float X, float Y)> MiddleOfTheRunAsync()
    {
        var from = await Handle(DepartureFromAlpha).BoundingBoxAsync() ?? throw new InvalidOperationException("The departure handle is not drawn.");
        var to = await Handle(ArrivalAtBeta).BoundingBoxAsync() ?? throw new InvalidOperationException("The arrival handle is not drawn.");
        // The departure handle starts at its time and the arrival handle ends at its time.
        return ((from.X + to.X + to.Width) / 2, (from.Y + to.Y + to.Height) / 2);
    }

    // The handles of train 101: its departure from Alpha and its arrival at Beta.
    private static readonly (int CallId, string Kind) DepartureFromAlpha = ((FirstTrainId * 10) + 1, "departure");
    private static readonly (int CallId, string Kind) ArrivalAtBeta = ((FirstTrainId * 10) + 2, "arrival");

    private ILocator UndoButton => Page.Locator(".graph-toolbar button.undo");

    private ILocator Handle((int CallId, string Kind) handle) =>
        Page.Locator($"g.time-handles rect.handle.{handle.Kind}[data-call-id='{handle.CallId}']");

    private ILocator HandleTitle((int CallId, string Kind) handle) => Handle(handle).Locator("title");

    private static System.Text.RegularExpressions.Regex EndsWith(string time) => new($"{time}$");

    // Presses on the handle and moves the mouse along the time axis by whole minutes, in a few steps like a hand
    // would, a little off the line too, which does not count.
    private async Task DragAsync(ILocator handle, int minutes, bool release)
    {
        var box = await handle.BoundingBoxAsync() ?? throw new InvalidOperationException("The handle is not drawn.");
        await DragAtAsync(box.X + (box.Width / 2), box.Y + (box.Height / 2), minutes, release);
    }

    private async Task DragAtAsync(float x, float y, int minutes, bool release)
    {
        var pixelsPerMinute = await Page.EvaluateAsync<double>(
            "() => { const l = document.querySelectorAll('.graph-container line.timeline'); return (l[1].x1.baseVal.value - l[0].x1.baseVal.value) / 60; }");
        await Page.Mouse.MoveAsync(x, y);
        await Page.Mouse.DownAsync();
        await Page.Mouse.MoveAsync((float)(x + (minutes * pixelsPerMinute)), y + 3, new MouseMoveOptions { Steps = 5 });
        if (release) await Page.Mouse.UpAsync();
    }

    // Saving is debounced, so the stored plan is polled until it holds what was edited.
    private async Task WaitForStoredTextAsync(string text)
    {
        for (var attempt = 0; attempt < 50; attempt++)
        {
            var stored = await Page.EvaluateAsync<string?>(
                """
                async (key) => {
                    const module = await import('/_content/Tellurian.Trains.Planning.Components/js/storage.js');
                    return await module.get(key);
                }
                """,
                ScheduleStorageKey);
            if (stored?.Contains(text, StringComparison.Ordinal) == true) return;
            await Page.WaitForTimeoutAsync(100);
        }
        Assert.Fail($"The stored plan never held {text}.");
    }

    private ILocator TrainLabel(int trainId) =>
        Page.Locator($"g.train-labels[data-train-id='{trainId}'] text.trainlabel").First;

    private async Task OpenTheGraphAsync()
    {
        await SeedPlanAsync();
        await Page.GotoAppAsync("/graphical-timetable", Idle);
        await Expect(Page.Locator("g.train-lines")).ToHaveCountAsync(2);
    }

    // The app boots on its own plan, so the one under test is put in the store it reads.
    private async Task SeedPlanAsync()
    {
        await Page.GotoAppAsync("/", Idle);
        await Page.EvaluateAsync(
            """
            async ([key, json]) => {
                const module = await import('/_content/Tellurian.Trains.Planning.Components/js/storage.js');
                await module.set(key, json);
            }
            """,
            new[] { ScheduleStorageKey, PlanJsonText() });
    }

    private static string PlanJsonText()
    {
        var plan = PlanFactory.CreatePlan("Graph interaction", "en");
        var timetable = plan.Timetable!;
        var layout = timetable.Layout;
        var alpha = (Station)layout.Add(NewStation(1, "Alpha", "A"));
        var beta = (Station)layout.Add(NewStation(2, "Beta", "B"));
        var stretch = new TrackStretch(1, alpha, beta, 10);
        layout.Add(stretch);
        var line = new TimetableStretch(1, "1");
        line.AddLast(stretch);
        timetable.Add(line);

        var passenger = timetable.TrainCategories.First(c => c.IsPassenger);
        AddTrain(timetable, FirstTrainId, 101, passenger, alpha, beta, Time.FromHourAndMinute(8, 0));
        AddTrain(timetable, SecondTrainId, 102, passenger, beta, alpha, Time.FromHourAndMinute(8, 10));
        plan.Reconcile();
        return Tellurian.Trains.Models.Timetables.Json.PlanFile.Write(plan);
    }

    private static void AddTrain(Timetable timetable, int id, int number, TrainCategory category, Station from, Station to, Time departure)
    {
        var train = new Train(id, number) { Category = category };
        train.Add(new StationCall((id * 10) + 1, from["1"], departure.AddMinutes(-10), departure));
        train.Add(new StationCall((id * 10) + 2, to["1"], departure.AddMinutes(30), departure.AddMinutes(35))).IsArrival = true;
        timetable.Add(train);
    }

    private static Station NewStation(int id, string name, string signature)
    {
        var station = new Station(id, name, signature) { IsManned = true };
        station.Add(new StationTrack(id * 10, "1") { DisplayOrder = 1 });
        return station;
    }
}
