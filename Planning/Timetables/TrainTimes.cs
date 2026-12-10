using Tellurian.Trains.Models.Timetables;

namespace Tellurian.Trains.Planning.Timetables;

/// <summary>
/// The times of every call of a train at one moment, kept so that they can be written back, such as to undo an
/// edit in the graphical timetable (see <c>TrainExtensionsForTimes</c> and <c>PlanExtensionsForTimes</c>). The calls are held by reference: a call
/// removed from the train in the meantime is left out when the times are written back.
/// </summary>
/// <param name="Train">The train.</param>
/// <param name="Calls">The times of its calls.</param>
public sealed record TrainTimes(Train Train, IReadOnlyList<CallTimes> Calls);
