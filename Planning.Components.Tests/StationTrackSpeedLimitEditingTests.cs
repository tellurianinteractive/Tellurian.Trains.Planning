using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Tellurian.Trains.Planning.App.Translations;
using Tellurian.Trains.Planning.Components.Pages;
using Tellurian.Trains.Planning.Components.Services;

namespace Tellurian.Trains.Planning.Components.Tests;

/// <summary>
/// Editing a station track's speed limit on the Operation locations tab: the limit a train runs the track's length
/// at when it arrives there or leaves from it. Empty means the track has no limit of its own.
/// </summary>
[TestClass]
public sealed class StationTrackSpeedLimitEditingTests
{
    private const int AlphaId = 1;
    private const int TrackId = 10;

    [TestMethod]
    public async Task ATypedSpeedLimitIsKeptOnTheTrack()
    {
        var plan = CreatePlan();
        await using var context = NewContext(plan);
        var tab = context.Render<OperationLocationsTab>();

        await EditLocationAsync(tab, "Alpha");
        await SpeedLimitField(tab).ChangeAsync(new ChangeEventArgs { Value = "30" });

        Assert.AreEqual(30, Track(plan).SpeedLimit);
    }

    [TestMethod]
    public async Task ClearingTheSpeedLimitLeavesTheTrackWithoutALimitOfItsOwn()
    {
        var plan = CreatePlan();
        Track(plan).SpeedLimit = 40;
        await using var context = NewContext(plan);
        var tab = context.Render<OperationLocationsTab>();

        await EditLocationAsync(tab, "Alpha");
        await SpeedLimitField(tab).ChangeAsync(new ChangeEventArgs { Value = "" });

        Assert.IsNull(Track(plan).SpeedLimit);
    }

    private static Plan CreatePlan()
    {
        var layout = new Layout { Name = "Line" };
        var alpha = layout.Add(new Station(AlphaId, "Alpha", "A") { IsManned = true });
        var beta = layout.Add(new Station(2, "Beta", "B") { IsManned = true });
        alpha.Add(new StationTrack(TrackId, "1") { DisplayOrder = 1 });
        beta.Add(new StationTrack(20, "1") { DisplayOrder = 1 });
        layout.Add(new TrackStretch(1, alpha, beta, 10));
        return Plan.Create("Line", new Timetable("Line", layout));
    }

    private static StationTrack Track(Plan plan) =>
        plan.Layout.OperationLocations.Single(location => location.Id == AlphaId).Tracks.Single(track => track.Id == TrackId);

    // The services the tab injects, with a translator that answers with the resource key.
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

    private static Task EditLocationAsync(IRenderedComponent<OperationLocationsTab> tab, string name) =>
        tab.FindAll("tr").First(row => row.TextContent.Contains(name, StringComparison.Ordinal))
            .QuerySelectorAll("button").Single(button => button.TextContent.Contains("Edit", StringComparison.Ordinal))
            .ClickAsync(new MouseEventArgs());

    private static AngleSharp.Dom.IElement SpeedLimitField(IRenderedComponent<OperationLocationsTab> tab) =>
        tab.Find("input[title='TrackSpeedLimitHelp']");
}
