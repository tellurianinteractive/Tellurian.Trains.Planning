using Tellurian.Trains.Models.Timetables;

namespace Tellurian.Trains.Planning.Timetables;

/// <summary>The arrival and departure of one call, as they are or as they would be after a change.</summary>
/// <param name="Call">The call.</param>
/// <param name="Arrival">Its arrival.</param>
/// <param name="Departure">Its departure.</param>
public readonly record struct CallTimes(StationCall Call, Time Arrival, Time Departure);
