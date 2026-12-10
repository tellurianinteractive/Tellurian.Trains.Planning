using Tellurian.Trains.Models.Timetables;

namespace Tellurian.Trains.Planning.Components.Scheduling;

/// <summary>
/// One leg of a train's line: standing on a station track (<see cref="IsAtStation"/>) or running between the
/// tracks of two adjacent stations. Usually one piece, but split at midnight and clipped to the visible window.
/// </summary>
/// <param name="From">When the leg starts: the arrival at a track, or the departure from the first station.</param>
/// <param name="To">When the leg ends: the departure from a track, or the arrival at the next station.</param>
/// <param name="FromTrack">The track the leg starts on.</param>
/// <param name="ToTrack">The track the leg ends on, the same as <paramref name="FromTrack"/> at a station.</param>
/// <param name="Pieces">The lines to draw.</param>
public sealed record TrainLeg(Time From, Time To, StationTrack FromTrack, StationTrack ToTrack, IReadOnlyList<(Offset Start, Offset End)> Pieces)
{
    /// <summary>Whether the leg is the train standing on a station track rather than running between stations.</summary>
    public bool IsAtStation => FromTrack.Equals(ToTrack);
}
