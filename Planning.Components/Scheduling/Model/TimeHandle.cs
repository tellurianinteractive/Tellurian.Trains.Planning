using Tellurian.Trains.Models.Timetables;
using Tellurian.Trains.Planning.Timetables;

namespace Tellurian.Trains.Planning.Components.Scheduling;

/// <summary>
/// A small square at one arrival or departure of the selected train, which the user drags along the time axis to
/// move that time (see <see cref="TimeHandleDrag"/>).
/// </summary>
/// <param name="Call">The call the time belongs to.</param>
/// <param name="Kind">Whether it is the call's arrival or its departure.</param>
/// <param name="StationIndex">The station's position in the graph.</param>
/// <param name="TrackIndex">The track's position at that station.</param>
/// <param name="Point">Where the time lies on the track.</param>
public sealed record TimeHandle(StationCall Call, CallTimeKind Kind, int StationIndex, int TrackIndex, Offset Point)
{
    /// <summary>The time the handle stands for.</summary>
    public Time Time => Kind == CallTimeKind.Arrival ? Call.Arrival : Call.Departure;
}
