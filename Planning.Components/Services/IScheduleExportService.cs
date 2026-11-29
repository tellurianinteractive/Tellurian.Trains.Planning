namespace Tellurian.Trains.Planning.Components.Services;

/// <summary>Serialises the loaded <see cref="Plan"/> for download.</summary>
public interface IScheduleExportService
{
    /// <summary>
    /// Writes the plan as a plan file, exactly as browser storage writes it, so the result round-trips
    /// back in via "Open schedule". Indented, because this is the copy a person may open and read.
    /// </summary>
    string ToJson(Plan plan);
}
