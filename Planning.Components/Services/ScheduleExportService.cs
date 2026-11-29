using Tellurian.Trains.Models.Timetables.Json;

namespace Tellurian.Trains.Planning.Components.Services;

/// <summary>
/// Serialises the loaded <see cref="Plan"/> for download. JSON today; SQLite (.db) to follow,
/// which will need the EF Core SQLite provider running in WebAssembly.
/// </summary>
internal sealed class ScheduleExportService : IScheduleExportService
{
    public string ToJson(Plan plan) => PlanFile.Write(plan, writeIndented: true);
}
