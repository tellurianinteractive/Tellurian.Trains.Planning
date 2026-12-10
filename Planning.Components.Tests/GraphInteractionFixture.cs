using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Tellurian.Trains.Planning.App.Translations;
using Tellurian.Trains.Planning.Components.Scheduling;
using Tellurian.Trains.Planning.Components.Services;

namespace Tellurian.Trains.Planning.Components.Tests;

/// <summary>
/// A plan and test context for editing in the graphical timetable: line Alpha — Beta with train 101 (08:00–08:30) and
/// train 102 (09:00–09:30), each standing one minute at both ends, and train 101 selected.
/// </summary>
internal static class GraphInteractionFixture
{
    internal const int FirstTrainId = 1;
    internal const int SecondTrainId = 2;

    internal static GraphSchedule CreateGraph(BunitContext context)
    {
        var timetable = context.Services.GetRequiredService<ScheduleStateService>().Timetable!;
        return new GraphSchedule(timetable.TimetableStretches.Single(), timetable);
    }

    internal static Plan CreatePlan(Time? firstDeparture = null)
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
    internal static BunitContext NewContext(Plan plan)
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
