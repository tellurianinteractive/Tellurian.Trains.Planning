namespace Tellurian.Trains.Planning.Timetables;

/// <summary>What putting a call on another track came to (see <c>PlanExtensions.MoveToTrack</c>).</summary>
public enum TrackChangeOutcome
{
    /// <summary>The call was already on that track; nothing changed.</summary>
    Unchanged,
    /// <summary>The call is on the new track, and the train's times follow the running time the new track gives.</summary>
    Moved,
    /// <summary>
    /// Nothing changed: the new times would take the train outside the plan's start or end time, or the track is not at
    /// the call's own location.
    /// </summary>
    Refused
}
