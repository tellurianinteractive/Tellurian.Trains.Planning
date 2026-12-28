using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Tellurian.Trains.Planning.App.Translations;
using Tellurian.Trains.Planning.Components.Services;
using Tellurian.Trains.Planning.Components.Stretches;

namespace Tellurian.Trains.Planning.Components.Tests;

/// <summary>
/// Turning a track stretch round on the Stretches tab, by swapping its operation locations: the side the stretch leaves
/// each location from follows the location, since Train Dispatch lays out a station's lines by it.
/// </summary>
[TestClass]
public sealed class TrackStretchTurningTests
{
    private const int AlphaId = 1;
    private const int BetaId = 2;

    [TestMethod]
    public async Task SwappingTheLocationsKeepsTheSideOfEach()
    {
        var plan = CreatePlan();
        await using var context = NewContext(plan);
        var editor = context.Render<TrackStretchesEditor>();

        await ClickAsync(editor, "Edit");
        await editor.FindAll("select")[0].ChangeAsync(new ChangeEventArgs { Value = "2" });
        await editor.FindAll("select")[1].ChangeAsync(new ChangeEventArgs { Value = "1" });
        await ClickAsync(editor, "Save");

        var stretch = plan.Layout.TrackStretches.Single();
        Assert.AreEqual((BetaId, AlphaId), (stretch.StartId, stretch.EndId));
        Assert.AreEqual((BetaId, AlphaId), (stretch.Start.Id, stretch.End.Id));
        Assert.AreEqual(ExitSide.Up, stretch.StartSide, "The side of Beta");
        Assert.AreEqual(ExitSide.Right, stretch.EndSide, "The side of Alpha");
    }

    [TestMethod]
    public async Task SavingWithoutSwappingLeavesTheSides()
    {
        var plan = CreatePlan();
        await using var context = NewContext(plan);
        var editor = context.Render<TrackStretchesEditor>();

        await ClickAsync(editor, "Edit");
        await ClickAsync(editor, "Save");

        var stretch = plan.Layout.TrackStretches.Single();
        Assert.AreEqual((AlphaId, BetaId), (stretch.StartId, stretch.EndId));
        Assert.AreEqual(ExitSide.Right, stretch.StartSide, "The side of Alpha");
        Assert.AreEqual(ExitSide.Up, stretch.EndSide, "The side of Beta");
    }

    private static Plan CreatePlan()
    {
        var layout = new Layout { Name = "Line" };
        var alpha = layout.Add(new Station(AlphaId, "Alpha", "A") { IsManned = true });
        var beta = layout.Add(new Station(BetaId, "Beta", "B") { IsManned = true });
        layout.Add(new TrackStretch(1, alpha, beta, 10) { StartSide = ExitSide.Right, EndSide = ExitSide.Up });
        return Plan.Create("Line", new Timetable("Line", layout));
    }

    // The services the editor injects, with a translator that answers with the resource key.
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

    private static Task ClickAsync(IRenderedComponent<TrackStretchesEditor> editor, string text) =>
        editor.FindAll("button").Single(button => button.TextContent.Trim() == text).ClickAsync(new MouseEventArgs());
}
