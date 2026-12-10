namespace Tellurian.Trains.Planning.Timetables;

/// <summary>Which of a call's two times is meant.</summary>
public enum CallTimeKind
{
    /// <summary>When the train arrives at the call; at the origin, when the loco driver starts duty.</summary>
    Arrival,
    /// <summary>When the train departs from the call; at the destination, when the loco driver ends duty.</summary>
    Departure
}
