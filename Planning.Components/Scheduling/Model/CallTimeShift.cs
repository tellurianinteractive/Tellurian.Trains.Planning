using Tellurian.Trains.Models.Timetables;
using Tellurian.Trains.Planning.Timetables;

namespace Tellurian.Trains.Planning.Components.Scheduling;

/// <summary>A time handle was dragged and released: which time of which call, and by how many whole minutes.</summary>
/// <param name="Call">The call.</param>
/// <param name="Kind">Its arrival or its departure.</param>
/// <param name="Minutes">How far it was moved; negative is earlier.</param>
public sealed record CallTimeShift(StationCall Call, CallTimeKind Kind, int Minutes);
