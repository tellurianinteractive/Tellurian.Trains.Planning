using Tellurian.Trains.Planning.Timetables;

namespace Tellurian.Trains.Planning.Components.Scheduling;

/// <summary>
/// Combined settings for timetable planning, including both timetable parameters and graph display settings.
/// </summary>
public record Settings
{
    public TimetableSettings Timetable { get; set; } = TimetableSettings.Default;
    public GraphSettings Graph { get; set; } = GraphSettings.Default;
}
